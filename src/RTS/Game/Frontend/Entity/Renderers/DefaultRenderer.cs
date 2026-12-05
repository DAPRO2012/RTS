using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class DefaultRenderer : IEntityRenderer
{
    public void Draw(EntitySnapshot entity, SpriteBatch spriteBatch, TextureManager textures)
    {
        Identifier id = new Identifier(entity.Type);
        TextureRegion region = textures.GetRegion(BuiltInRegistries.ENTITY_TYPES.GetRegistryIdentifier(), id);

        Vector2 tileSize = new Vector2(IChunk.TileSize);

        region?.Draw(
            spriteBatch,
            entity.Position * tileSize,
            Color.White,
            (entity.Dimensions * tileSize).ToPoint(),
            entity.Rotation
        );
    }
}