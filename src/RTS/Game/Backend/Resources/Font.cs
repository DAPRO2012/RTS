using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;
using SpriteFontPlus;

public class Font
{
    public SpriteFont SpriteFont { get; private set; }

    public Font(Identifier id, ContentManager content)
    {
        string rootDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, content.RootDirectory, "assets");
        string path = new Path(rootDir, id.GetNamespace(), id.GetPath()).ToString();

        byte[] ttfData = File.ReadAllBytes(path);

        TtfFontBakerResult bakedFont = TtfFontBaker.Bake(
            ttfData,
            100,
            1024, 1024,
            [ 
                CharacterRange.BasicLatin,
                CharacterRange.Latin1Supplement,
                CharacterRange.LatinExtendedA 
            ]
        );

        SpriteFont = bakedFont.CreateSpriteFont(Main.GetDevice());
    }

    public void Draw(string text, Vector2 position, Color color, SpriteBatch spriteBatch, int size = 25, float rot = 0f)
    {
        float scale = size / 100f;
        Vector2 textSize = SpriteFont.MeasureString(text) * scale;
        textSize.X = 0;

        spriteBatch.DrawString(SpriteFont, text, position - (textSize / 2f), color, rot, new(0, 0), scale, SpriteEffects.None, 0f);
    }
    public void DrawCentered(string text, Vector2 position, Color color, SpriteBatch spriteBatch, int size = 25, float rot = 0f)
    {   
        float scale = size / 100f;
        Vector2 textSize = SpriteFont.MeasureString(text) * scale;

        spriteBatch.DrawString(SpriteFont, text, position - (textSize / 2f), color, rot, new(0, 0), scale, SpriteEffects.None, 0f);
    }
    public void DrawScaledToFit(string text, Vector2 leftPosition, Vector2 bounds, Color color, SpriteBatch spriteBatch)
    {
        if (string.IsNullOrEmpty(text))
            return;

        Vector2 baseSize = SpriteFont.MeasureString(text);
        if (baseSize.X == 0 || baseSize.Y == 0)
            return;

        float scaleX = bounds.X / baseSize.X;
        float scaleY = bounds.Y / baseSize.Y;

        float scale = Math.Min(scaleX, scaleY);

        spriteBatch.DrawString(SpriteFont, text, leftPosition, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}