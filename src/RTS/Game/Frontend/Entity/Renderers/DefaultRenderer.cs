using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class DefaultRenderer : IEntityRenderer
{
    public void Draw(EntitySnapshot entity, SpriteBatch spriteBatch, TextureManager textures)
    {
        Identifier typeId = new Identifier(entity.Type);
        EntityType type = BuiltInRegistries.ENTITY_TYPES.Get(typeId);

        TextureRegion region = textures.GetRegion(BuiltInRegistries.ENTITY_TYPES.GetRegistryIdentifier(), typeId);

        Vector2 tileSize = new Vector2(IChunk.TileSize);

        region?.Draw(
            spriteBatch,
            entity.Position * tileSize,
            Color.White,
            (type.Dimensions * tileSize).ToPoint(),
            entity.Rotation
        );
    }
}