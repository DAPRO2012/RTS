using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ClientLevel : Level<ClientChunk>
{
    private readonly Dictionary<int, EntitySnapshot> _entitySnapshots = [];
    public void UpdateEntityFromSnapshot(EntitySnapshot snapshot) =>
        _entitySnapshots[snapshot.Id] = snapshot;

    public bool RemoveChunk(Point position) =>
        loadedChunks.Remove(position);
    public void SetChunk(Point position, ClientChunk chunk) =>
        loadedChunks[position] = chunk;
    public void SetChunk(Point position, ChunkSnapshot snapshot)
    {
        if (!loadedChunks.TryGetValue(position, out ClientChunk chunk))
        {
            chunk = new(position);
            loadedChunks.Add(position, chunk);
        }
        chunk.UpdateWithSnapshot(snapshot);
    }

    public void BuildCache(SpriteBatch sb, TextureManager tm)
    {
        foreach (ClientChunk chunk in loadedChunks.Values.ToArray())
            chunk.BuildCache(sb, tm, this);
        foreach (EntitySnapshot snapshot in _entitySnapshots.Values)
            BuiltInRegistries.ENTITY_TYPES.Get(new Identifier(snapshot.Type));
    }

    public void Draw(SpriteBatch spriteBatch, TextureManager manager)
    {
        foreach (ClientChunk chunk in loadedChunks.Values)
            chunk.DrawBase(spriteBatch);
        foreach (ClientChunk chunk in loadedChunks.Values)
            chunk.DrawOverlays(spriteBatch);
        foreach (EntitySnapshot snapshot in _entitySnapshots.Values)
            snapshot.Draw(spriteBatch, manager);
    }

    protected override int GetTileFromChunk(
        Point chunkPosition,
        Point inChunkPosition,
        WorldLayer layer
    )
    {
        if (!loadedChunks.TryGetValue(chunkPosition, out ClientChunk chunk))
            return 0;

        return chunk.GetTile(inChunkPosition.X, inChunkPosition.Y, layer);
    }
}