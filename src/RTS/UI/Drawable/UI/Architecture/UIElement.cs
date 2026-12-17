using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public abstract class UIElement
{
    public ILayout Layout { get; set; }
    public Rectangle Bounds { get; private set; }
    public bool IsVisible { get; set; } = true;
    public bool IsEnabled { get; set; } = true;

    public Color BackgroundColor = Color.White;

    public readonly List<UIElement> Children = [];

    public virtual void Arrange(Rectangle parentBounds)
    {
        if (Layout != null)
            Bounds = Layout.Arrange(parentBounds);
    }

    public virtual bool HandlePointerPressed() => false;

    public virtual void Update(GameTime gameTime) { }
    public virtual void Draw(SpriteBatch batch, UIRenderer renderer)
    {
        if (!IsVisible)
            return;

        renderer.Fill(batch, Bounds, BackgroundColor);

        foreach (var child in Children)
            child.Draw(batch, renderer);
    }
}