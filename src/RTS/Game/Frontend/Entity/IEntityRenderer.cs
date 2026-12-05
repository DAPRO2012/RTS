using Microsoft.Xna.Framework.Graphics;

public interface IEntityRenderer
{
    void Draw(EntitySnapshot entity, SpriteBatch spriteBatch, TextureManager textures);
}