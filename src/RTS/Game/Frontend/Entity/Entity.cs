using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public record EntitySnapshot(int Id, string Type, Vector2 Position, Vector2 Dimensions, float Rotation = 0f)
{
    public void Draw(SpriteBatch sb, TextureManager manager)
    {
        Identifier id = new Identifier(Type);
        IEntityRenderer renderer = BuiltInRegistries.ENTITY_RENDERERS.Get(id) ?? EntityRenderers.DEFAULT;
        renderer.Draw(this, sb, manager);
    }
};

public abstract class Entity
{
    private static readonly AABB INITIAL_BB = new(0, 0, 0, 0);

    private readonly ServerLevel _level;
    private readonly EntityType _entityType;
    public EntityType EntityType =>
        _entityType;
    private Vector2 dimensions = new Vector2(1.5f, 1.5f);
    public Vector2 Dimensions =>
        dimensions;
    private Vector2 position;
    public Vector2 Position =>
        position;
    public Point BlockPosition =>
        new Point((int)Math.Floor(Position.X), (int)Math.Floor(Position.Y));
    public Point CurrChunkPosition =>
        BlockPosition / new Point(IChunk.ChunkSize);
    public Point ChunkPosition =>
        new Point(BlockPosition.X % IChunk.ChunkSize, BlockPosition.Y % IChunk.ChunkSize);
    private Vector2 velocity = Vector2.Zero;
    private Vector2? lastKnownPosition;
    private Vector2 lastKnownSpeed;
    public bool HasMovementInput { get; set; }
    private float rot = 0f;
    public float Rotation =>
        rot;
    private int id;
    private AABB bb = INITIAL_BB;
    private readonly ISet<string> _tags = new HashSet<string>();
    public ISet<string> Tags => _tags;
    public bool NoPhysics = false;
    public bool Collision;
    private bool _changed = true;
    public bool Changed
    {
        get
        {
            bool returnVal = _changed;
            _changed = false;
            return returnVal;
        }
        set
        {
            _changed = value;
        }
    }
    public RemovalReason? removal = null;

    public Entity(ServerLevel level, EntityType type)
    {
        _level = level;
        _entityType = type;
        id = level.ConsumeNextEntityId();
    }

    public int GetId() {
        if (id == 0) {
            throw new Exception("Tried to access entity ID before ID assignment");
        } else {
            return id;
        }
    }

    public bool AddTag(string tag) =>
        _tags.Add(tag);
    public bool RemoveTag(string tag) =>
        _tags.Remove(tag);

    public void Tick(float delta)
    {
        ApplyFriction(delta);
        Move(velocity * delta);
        ComputeSpeed();
    }

    protected void ComputeSpeed()
    {   
        if (!lastKnownPosition.HasValue)
            lastKnownPosition = position;
        lastKnownSpeed = position - lastKnownPosition.Value;
        lastKnownPosition = position;
    }

    public void SetVelocity(Vector2 velocity) =>
        this.velocity = velocity;
    public void SetVelocity(float xd, float yd)
    {
        velocity.X = xd;
        velocity.Y = yd;
    }
    public void AddVelocity(Vector2 momentum) =>
        velocity += momentum;
    public void AddVelocity(float xd, float yd)
    {
        velocity.X += xd;
        velocity.Y += yd;
    }
    public Vector2 GetVelocity() =>
        velocity;
    public void ApplyFriction(float delta)
    {
        if (HasMovementInput)
            return;

        float speed = velocity.Length();
        if (speed == 0f)
            return;

        int tileId = _level.GetTile(BlockPosition, WorldLayer.Ground);
        Ground tile = BuiltInRegistries.GROUNDS.Get(tileId);
        if (tile is null)
            throw new InvalidOperationException($"Ground tile {tileId} is not registered.");

        float friction = tile.Friction * delta;
        if (friction <= 0f)
            return;

        velocity = speed <= friction
            ? Vector2.Zero
            : velocity * ((speed - friction) / speed);
    }

    public void SetRot(float rot) =>
        this.rot = rot;

    public void SetPos(Vector2 position) =>
        SetPos(position.X, position.Y);
    public void SetPos(float x, float y)
    {
        Changed = true;
        SetPosRaw(x, y);
    }
    public void SetPosRaw(float x, float y)
    {
        if (position.X != x || position.Y != y)
        {
            position = new Vector2(x, y);
            bb = BoxAt(position);
            Collision = false;
        }
    }

    public void Move(Vector2 velocity)
    {
        if (NoPhysics)
        {
            Collision = false;
            SetPos(position + velocity);

        } else
        {
            Vector2 movement = Collide(velocity);
            float movementLength = movement.LengthSquared();
            if (movementLength > 1.0E-7 || velocity.LengthSquared() - movementLength < 1.0E-7)
            {
                Vector2 newPosition = position + movement;
                SetPos(newPosition);
            }

            Collision = !(velocity == movement);
        }
    }

    public Vector2 Collide(Vector2 velocity)
    {
        AABB box = BoxAt(position);

        AABB destination = BoxAt(position + velocity);
        AABB searchArea = new(
            Math.Min(box.MinX, destination.MinX),
            Math.Min(box.MinY, destination.MinY),
            Math.Max(box.MaxX, destination.MaxX),
            Math.Max(box.MaxY, destination.MaxY)
        );

        ImmutableList<AABB> colliders =
            CollectColliders(this, _level, [], searchArea);
        
        float dx = velocity.X;

        foreach(AABB obstacle in colliders)
        {
            bool overlapsY = box.MinY < obstacle.MaxY && box.MaxY > obstacle.MinY;
            if (!overlapsY)
                continue;

            if (dx > 0 && box.MaxX <= obstacle.MinX &&
                box.MaxX + dx > obstacle.MinX)
            {
                dx = Math.Min(dx, obstacle.MinX - box.MaxX);
            }
            else if (dx < 0 && box.MinX >= obstacle.MaxX &&
                    box.MinX + dx < obstacle.MaxX)
            {
                dx = Math.Max(dx, obstacle.MaxX - box.MinX);
            }
        }

        box = BoxAt(position + new Vector2(dx, 0));
        float dy = velocity.Y;

        foreach (AABB obstacle in colliders)
        {
            bool overlapsX = box.MinX < obstacle.MaxX && box.MaxX > obstacle.MinX;
            if (!overlapsX)
                continue;

            if (dy > 0 && box.MaxY <= obstacle.MinY &&
                box.MaxY + dy > obstacle.MinY)
            {
                dy = Math.Min(dy, obstacle.MinY - box.MaxY);
            }
            else if (dy < 0 && box.MinY >= obstacle.MaxY &&
                    box.MinY + dy < obstacle.MaxY)
            {
                dy = Math.Max(dy, obstacle.MaxY - box.MinY);
            }
        }

        return new Vector2(dx, dy);
    }

    private static ImmutableList<AABB> CollectColliders(Entity source, ServerLevel level, ImmutableList<AABB> entityColliders, AABB boundingBox)
    {
        ImmutableList<AABB>.Builder colliders = ImmutableList.CreateBuilder<AABB>();
        if (!entityColliders.IsEmpty)
            colliders.AddRange(entityColliders);

        colliders.AddRange(level.GetBlockCollisions(source, boundingBox));
        return colliders.ToImmutable();
    }

    private AABB BoxAt(Vector2 topLeft) =>
        new(topLeft.X, topLeft.Y,
            topLeft.X + bb.Width, topLeft.Y + bb.Height);

    public AABB GetBox() =>
        bb;


    public EntitySnapshot GenerateSnapshot() =>
        new EntitySnapshot(
            GetId(),
            BuiltInRegistries.ENTITY_TYPES.GetKey(EntityType).ToString(),
            Position,
            Dimensions,
            Rotation
        );


    public bool IsRemoved() =>
        removal.HasValue;

    public struct RemovalReason(bool destroy, bool save)
    {
        public static readonly RemovalReason KILLED = new(true, false);
        public static readonly RemovalReason DISCARDED = new(true, false);
        public static readonly RemovalReason UNLOADED_TO_CHUNK = new(false, true);

        private readonly bool destroy = destroy;
        private readonly bool save = save;

        public bool ShouldDestroy() => destroy;
        public bool ShouldSave() => save;
    }
}

public abstract class Entity<TSelf> : Entity where TSelf : Entity
{
    private readonly EntityType<TSelf> _entityType;

    protected Entity(EntityType<TSelf> entityType, ServerLevel level) : base(level, entityType)
    {
        _entityType = entityType;
    }
}