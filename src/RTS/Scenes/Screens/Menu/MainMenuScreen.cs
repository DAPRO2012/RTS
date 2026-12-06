using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class MainMenuScreen : Screen
{
    public List<UIElement> Elements { get; private set; } = [];
    public UIRouter router;

    public MainMenuScreen(ContentManager manager, ScreenManager screenManager, UIRenderer renderer) : base("Menu", manager, screenManager, renderer)
    {
        router = new UIRouter(Elements);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Elements.ForEach(e =>
        {
            e.Arrange(Main.Dimensions.Bounds);
            e.Update(gameTime);
        });
        router.Route();
    }

    public override void DrawWidgets(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Elements.ForEach(e => e.Draw(spriteBatch, _renderer));
        base.DrawWidgets(gameTime, spriteBatch);
    }
}