using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ToolButtonElement(Level<ClientChunk> level) : StretchableElement
{
    public Identifier Texture;
    public Color TextureColor = Color.White;
    
    private Identifier GetToolTexture(Identifier textureName) =>
        new Identifier([textureName.GetNamespace(), "textures", "scenes", "game", "sidebar", "tools", textureName.GetPath()]);
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    public override void Draw(SpriteBatch batch, UIRenderer renderer)
    {
        base.Draw(batch, renderer);

        Point sideSize = SideSize;
        Point centerSize = CenterSize;

        int left = Bounds.X;
        int top = Bounds.Y;

        Rectangle center = new Rectangle(left + sideSize.X, top + sideSize.Y, centerSize.X, centerSize.Y);
        renderer.Texture(batch, GetToolTexture(Texture), center, Color.White);
    }
}