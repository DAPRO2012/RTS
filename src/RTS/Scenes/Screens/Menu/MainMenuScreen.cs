using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class MainMenuScreen : Screen
{
    public const int MenuButtonWidth = 200;
    public const int MenuButtonHeight = 50;
    public const int MenuButtonPadding = 10;

    public List<UIElement> Buttons { get; private set; } = [];
    public UIRouter router;

    public MainMenuScreen(ContentManager manager, ScreenManager screenManager, UIRenderer renderer) : base("Menu", manager, screenManager, renderer)
    {
        router = new UIRouter(Buttons);

        AddButton(
            "Play",
            (obj, e) =>
                Scene.Set(Identifier.fromDefaultNamespace("game")),
            manager
        );
    }

    public void AddButton(string text, Action<object, EventArgs> action, ContentManager manager)
    {
        ButtonElement buttonElement = new ButtonElement()
        {
            BackgroundColor = Color.Black
        };
        buttonElement.Clicked += (sender, e) => action(sender, e);

        TextElement textElement = new TextElement()
        {
            Text = text,
            Align = TextAlign.Center,
            BackgroundColor = Color.Transparent
        };
        textElement.SetFont(Identifier.fromDefaultNamespace("fonts/Silkscreen-Regular.ttf"), manager);
        buttonElement.Children.Add(textElement);

        AnchorLayout layout = new AnchorLayout(
            Min: new Vector2(0.5f, 0f),
            Max: new Vector2(0.5f, 0f),
            OffsetMin: new Vector2(-MenuButtonWidth / 2f, MenuButtonPadding + (MenuButtonHeight * Buttons.Count)),
            OffsetMax: new Vector2(MenuButtonWidth / 2f, (MenuButtonHeight + MenuButtonPadding) * (Buttons.Count + 1))
        );

        buttonElement.Layout = layout;
        textElement.Layout = new AnchorLayout(
            Min: Vector2.Zero,
            Max: Vector2.One,
            OffsetMin: Vector2.Zero,
            OffsetMax: Vector2.Zero
        );
        Buttons.Add(buttonElement);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Buttons.ForEach(e =>
        {
            e.Arrange(Main.Dimensions.Bounds);
            ArrangeChildren(e);
            e.Update(gameTime);
        });
        router.Route();
    }

    public override void DrawWidgets(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Buttons.ForEach(e => e.Draw(spriteBatch, _renderer));
        base.DrawWidgets(gameTime, spriteBatch);
    }

    private static void ArrangeChildren(UIElement parent)
    {
        foreach (UIElement child in parent.Children)
        {
            child.Arrange(parent.Bounds);
            ArrangeChildren(child);
        }
    }
}