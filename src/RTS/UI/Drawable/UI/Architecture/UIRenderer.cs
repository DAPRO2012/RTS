using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public sealed class UIRenderer(TextureManager textures)
{
    private TextureRegion _white;

    public void Fill(SpriteBatch batch, Rectangle bounds, Color color)
    {
        _white ??= textures.GetRequiredRegion(
            Identifier.fromDefaultNamespace("textures/blank.png"));
        _white.Draw(batch, bounds, color);
    }

    public void Texture(
        SpriteBatch batch,
        Identifier textureId,
        Rectangle bounds,
        Color tint)
    {
        textures.GetRequiredRegion(textureId).Draw(batch, bounds, tint);
    }
    public void Texture(
        SpriteBatch batch,
        Identifier textureId,
        Rectangle bounds,
        Color tint,
        float rotation = 0f)
    {
        textures.GetRequiredRegion(textureId).Draw(batch, bounds.Location.ToVector2(), tint, bounds.Size, rotation: rotation);
    }
}