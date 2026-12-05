using System;
using Microsoft.Xna.Framework;

public abstract class EntityType
{
    public EntityCategory Category { get; }
    public bool Serialize { get; }
    public Vector2 Dimensions { get; }
    public IEntityRenderer Renderer { get; }

    protected EntityType(EntityCategory category, bool serialize, Vector2 dimensions, IEntityRenderer renderer)
    {
        Category = category;
        Serialize = serialize;
        Dimensions = dimensions;
        Renderer = renderer;
    }
}

public class EntityType<T> : EntityType where T : Entity
{
    //Defaults
    private static readonly Vector2 defaultDimensions = new Vector2(0.9f, 0.9f);

    protected readonly Func<ServerLevel, T> _factory;

    public T Create(ServerLevel level)
    {
        T entity = _factory(level);
        level.AddFreshEntity(entity);
        return entity;
    }

    public EntityType(Func<ServerLevel, T> factory, EntityCategory category, bool serialize = true, Vector2? dimensions = null, IEntityRenderer renderer = null)
        : base(category, serialize, dimensions ?? defaultDimensions, renderer ?? EntityRenderers.DEFAULT)
    {
        _factory = factory;
    }

    public class Builder
    {
        private readonly Func<ServerLevel, T> _factory;
        private readonly EntityCategory _category;

        private bool serialize = true;
        private Vector2 dimensions = Vector2.One;
        private IEntityRenderer renderer = EntityRenderers.DEFAULT;

        private Builder(Func<ServerLevel, T> factory, EntityCategory category)
        {
            _factory = factory;
            _category = category;
        }

        public static Builder Of(Func<ServerLevel, T> factory, EntityCategory category)
        {
            return new Builder(factory, category);
        }

        public Builder NoSave()
        {
            serialize = false;
            return this;
        }

        public Builder WithDimensions(Vector2 dimensions)
        {
            this.dimensions = dimensions;
            return this;
        }

        public Builder WithRenderer(IEntityRenderer renderer)
        {
            this.renderer = renderer;
            return this;
        }

        public EntityType<T> Build() =>
            new EntityType<T>(
                _factory,
                _category,
                serialize,
                dimensions,
                renderer
            );
    }
}