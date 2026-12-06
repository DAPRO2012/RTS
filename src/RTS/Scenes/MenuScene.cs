using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class MenuScene(ContentManager content, TextureManager textureManager, ScreenManager manager) : Scene(content, manager)
{
    private readonly Identifier _gradientId = Identifier.fromDefaultNamespace("textures/scenes/menu/menu_grad.png");
    private readonly UIRenderer renderer = new(textureManager);
    private readonly List<UIElement> Elements = [];
    private UIRouter router;

    public int MenuButtonWidth = 200;
    public int MenuButtonHeight = 50;
    public int MenuButtonPadding = 10;
    public TextElement PlayText = new()
    {
        BackgroundColor = Color.Black,
        Text = "Play"
    };
    public ButtonElement PlayButton = new()
    {
        BackgroundColor = Color.Black
    };

    public override void Initialize(ContentManager content)
    {
        router = new UIRouter(Elements);

        PlayText.SetFont(Identifier.fromDefaultNamespace("fonts/Silkscreen-Regular.ttf"), content);

        PlayButton.Layout = new AnchorLayout(
            Min: new Vector2(0.5f, 0f),
            Max: new Vector2(0.5f, 0f),
            OffsetMin: new Vector2(-MenuButtonWidth / 2f, MenuButtonPadding),
            OffsetMax: new Vector2(MenuButtonWidth / 2f, MenuButtonHeight + MenuButtonPadding)
        );
        PlayText.Layout = new AnchorLayout(
            Min: new Vector2(0.5f, 0f),
            Max: new Vector2(0.5f, 0f),
            OffsetMin: new Vector2(-MenuButtonWidth / 2f, MenuButtonPadding),
            OffsetMax: new Vector2(MenuButtonWidth / 2f, MenuButtonHeight + MenuButtonPadding)
        );

        PlayButton.Clicked += (obj, e) => Set(Identifier.fromDefaultNamespace("game"), ScreenManager);

        PlayButton.Children.Add(PlayText);
        Elements.Add(PlayButton);
    }

    public override void Update(GameTime gt)
    {
        PlayButton.Arrange(Main.Dimensions.Bounds);
        PlayText.Arrange(Main.Dimensions.Bounds);

        Elements.ForEach(e => e.Update(gt));
        router.Route();
    }

    public override void Draw(GameTime gt, SpriteBatch sb)
    {
        sb.GraphicsDevice.Clear(Color.White);

        sb.Begin(samplerState:SamplerState.PointClamp);
            int gradHeight = (int)Math.Floor(Main.Dimensions.Height / 2f);
            textureManager.GetRequiredRegion(_gradientId).Draw(
                sb,
                new Rectangle(0, Main.Dimensions.Height - gradHeight, Main.Dimensions.Width, gradHeight),
                Color.White);
            Elements.ForEach(e => e.Draw(sb, renderer));
        sb.End();
    }
}