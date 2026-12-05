using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Xna.Framework;

public abstract class Level<TChunk> : ILevel where TChunk : IChunk
{
    protected Dictionary<Point, TChunk> loadedChunks = [];

    public IChunk GetChunk(Point position) =>
        loadedChunks.GetValueOrDefault(position);

    public ReadOnlyDictionary<Point, IChunk> GetChunks() =>
        new(
            loadedChunks.ToDictionary(entry => entry.Key, entry => (IChunk)entry.Value)
        );

    public int GetTile(Point position, WorldLayer layer) =>
        GetTile(position.X, position.Y, layer);

    public int GetTile(int x, int y, WorldLayer layer)
    {
        Point chunkPosition = new(
            (int)Math.Floor(x / (float)IChunk.ChunkSize),
            (int)Math.Floor(y / (float)IChunk.ChunkSize)
        );
        Point inChunkPosition = new(
            x - chunkPosition.X * IChunk.ChunkSize,
            y - chunkPosition.Y * IChunk.ChunkSize
        );

        return GetTileFromChunk(chunkPosition, inChunkPosition, layer);
    }

    protected abstract int GetTileFromChunk(
        Point chunkPosition,
        Point inChunkPosition,
        WorldLayer layer
    );
}
