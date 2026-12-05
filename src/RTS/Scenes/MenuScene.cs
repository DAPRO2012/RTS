using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class MenuScene(ContentManager content, TextureManager textureManager, ScreenManager manager) : Scene(content, manager)
{
    private readonly Identifier _gradientId = Identifier.fromDefaultNamespace("textures/scenes/menu/menu_grad.png");
    private readonly UIRenderer renderer = new(textureManager);

    public int MenuButtonWidth = 200;
    public int MenuButtonHeight = 50;
    public TextElement ContinueButton = new()
    {
        BackgroundColor = Color.Black,
        Text = "Continue"
    };


    public override void Initialize(ContentManager content)
    {
        ContinueButton.SetFont(Identifier.fromDefaultNamespace("fonts/Silkscreen-Regular.ttf"), content);
        ContinueButton.Layout = new AnchorLayout(
            Min: new Vector2(0.5f, 1.0f),
            Max: new Vector2(0.5f, 1.0f),
            OffsetMin: new Vector2(-MenuButtonWidth / 2f, -10 - MenuButtonHeight),
            OffsetMax: new Vector2(MenuButtonWidth / 2f, -10)
        );

        Elements.Add(ContinueButton);
    }

    public override void Update(GameTime gt)
    {
        Elements.ForEach(e => e.Update(gt));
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
            ContinueButton.Arrange(Main.Dimensions.Bounds);
            Elements.ForEach(e => e.Draw(sb, renderer));
        sb.End();
    }
}