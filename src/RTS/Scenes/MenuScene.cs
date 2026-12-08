using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class MenuScene(ContentManager content, TextureManager textureManager) : Scene(content)
{
    private readonly Identifier _gradientId = Identifier.fromDefaultNamespace("textures/scenes/menu/menu_grad.png");
    private readonly UIRenderer renderer = new(textureManager);

    public MainMenuScreen menuScreen;

    public override void Initialize(ContentManager content)
    {
        menuScreen = new(content, ScreenManager, renderer);
        menuScreen.Open();
    }

    public override void Update(GameTime gt) { }

    public override void Draw(GameTime gt, SpriteBatch sb)
    {
        sb.GraphicsDevice.Clear(Color.White);

        sb.Begin(samplerState:SamplerState.PointClamp);
            int gradHeight = (int)Math.Floor(Main.Dimensions.Height / 2f);
            textureManager.GetRequiredRegion(_gradientId).Draw(
                sb,
                new Rectangle(0, Main.Dimensions.Height - gradHeight, Main.Dimensions.Width, gradHeight),
                Color.White);
        sb.End();
    }
}