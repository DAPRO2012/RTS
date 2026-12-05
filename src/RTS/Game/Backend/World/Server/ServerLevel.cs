using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using Microsoft.Xna.Framework;
using RTS;

public class ServerLevel : Level<ServerChunk>, ITickable
{
    private readonly Logger LOGGER = LogUtils.GetLogger();

    private int nextEntityId = 1;
    protected readonly Dictionary<int, Entity> _entities = [];
    public ReadOnlyDictionary<int, Entity> Entities => _entities.AsReadOnly();
    public Queue<Entity> UpdatedEntities = [];

    protected readonly static SavedStorage WorldStorage = new(new(AppContext.BaseDirectory, "data", "saves"));
    private readonly string _worldName;
    private readonly ChunkGenerator _generator;

    public void AddFreshEntity(Entity entity, Vector2? position = null)
    {
        int id = entity.GetId();
        if (id >= nextEntityId || !_entities.TryAdd(id, entity))
            LOGGER.Error("Tried adding entity with already registered Id.");
        else
        {
            if (position != null)
                entity.SetPosRaw(position.Value.X, position.Value.Y);
        }
    }

    public IChunk GetChunk(int x, int y) =>
        GetChunk(new Point(x, y));

    public bool IsLoaded(Point point) => loadedChunks.ContainsKey(point);

    private Path GetChunkFile(Point pos) =>
        new(_worldName, "Chunks", FormattableString.Invariant($"Chunk_{pos.X}_{pos.Y}.dat"));

    private readonly Pipeline<ChunkEvent.Load> _chunkLoadPipeline = new Pipeline<ChunkEvent.Load>()
        .WithStep(e => Main.EVENT_BUS.Publish(e))
        .WithStep(e => { e.Level.loadedChunks[e.Position] = e.Chunk.Value; });
    private readonly Pipeline<ChunkEvent.Unload> _chunkUnloadPipeline = new Pipeline<ChunkEvent.Unload>()
        .WithStep(e => Main.EVENT_BUS.Publish(e))
        .WithStep(e => { if (e.Chunk.Value.IsChanged) WorldStorage.WriteCodecToDisk(e.Level.GetChunkFile(e.Position), e.Chunk.Value, ServerChunk.CODEC); })
        .WithStep(e => e.Level.loadedChunks.Remove(e.Position));

    public DataResult<ServerChunk> LoadChunk(Point pos)
    {
        Path ChunkFile = GetChunkFile(pos);
        DataResult<ServerChunk> ChunkResult;
        if (loadedChunks.ContainsKey(pos))
            ChunkResult = new DataResult<ServerChunk>.Success<ServerChunk>((ServerChunk)GetChunk(pos));
        else if (ChunkFile.IsFile())
            ChunkResult = WorldStorage.ReadCodecFromDisk(ChunkFile, ServerChunk.CODEC);
        else
            ChunkResult = _generator.Generate(pos);

        if (ChunkResult.IsSuccess())
        {
            ChunkEvent.Load loadEvent = new ChunkEvent.Load(this, ChunkResult.ResultOrPartial(), pos);
            _chunkLoadPipeline.Run(loadEvent);
            if (loadEvent.IsEventEnding())
                return new DataResult<ServerChunk>.Error<ServerChunk>("Pipeline ended.", ChunkResult.ResultOrPartial());
        }
        return ChunkResult;
    }
    public ServerChunk UnloadChunk(Point pos)
    {
        if (loadedChunks.TryGetValue(pos, out ServerChunk Chunk))
        {
            Path ChunkFile = GetChunkFile(pos);

            ChunkEvent.Unload unloadEvent = new ChunkEvent.Unload(this, Optional.Of(Chunk), pos);
            _chunkUnloadPipeline.Run(unloadEvent);
        }
        return Chunk;
    }

    public ServerLevel(string worldName, int seed = 1)
    {
        _worldName = worldName;
        _generator = new(seed);
    }

    protected override int GetTileFromChunk(
        Point chunkPosition,
        Point inChunkPosition,
        WorldLayer layer
    )
    {
        ServerChunk chunk = LoadChunk(chunkPosition).Result().GetValue();
        return chunk.GetTile(inChunkPosition.X, inChunkPosition.Y, layer);
    }

    public ImmutableList<AABB> GetBlockCollisions(Entity source, AABB boundingBox)
    {
        ImmutableList<AABB>.Builder returnList = ImmutableList.CreateBuilder<AABB>();

        Vector2 bbMins = boundingBox.Mins;
        Point minChunk = new Point((int)Math.Floor(bbMins.X / IChunk.ChunkSize), (int)Math.Floor(bbMins.Y / IChunk.ChunkSize));

        Vector2 bbMaxes = boundingBox.Maxes;
        Point maxChunk = new Point((int)Math.Ceiling(bbMaxes.X / IChunk.ChunkSize), (int)Math.Ceiling(bbMaxes.Y / IChunk.ChunkSize));

        for (int chunkX = minChunk.X; chunkX <= maxChunk.X; chunkX++)
        for (int chunkY = minChunk.Y; chunkY <= maxChunk.Y; chunkY++)
        {
            IChunk chunk = GetChunk(chunkX, chunkY);
            returnList.AddRange(
                chunk.GetBlockCollisions()
            );
        }

        return returnList.ToImmutable();
    }

    public int GetNextEntityId() =>
        nextEntityId;
    public int ConsumeNextEntityId() =>
        nextEntityId++;

    public void Tick(float delta)
    {
        foreach (var entity in _entities)
        {
            Entity val = entity.Value;
            val.Tick(delta);
            if (val.Changed)
                UpdatedEntities.Enqueue(val);
        }
    }
}