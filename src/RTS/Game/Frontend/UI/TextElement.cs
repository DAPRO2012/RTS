using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

public enum TextAlign
{
    Left,
    Center,
    Right
}

public class TextElement : UIElement
{
    public string Text { get; set; }
    public TextAlign Align { get; set; } = TextAlign.Left;
    public int FontMargin { get; set; } = 5;
    public Color Color { get; set; } = Color.White;
    public Identifier Font { get; private set; }
    private Font _font;

    public void SetFont(Identifier fontLoc, ContentManager manager)
    {
        Font = fontLoc;
        _font = new Font(fontLoc, manager);
    }

    public void SetFont(Font font) => _font = font;

    public override void Draw(SpriteBatch batch, UIRenderer renderer)
    {
        base.Draw(batch, renderer);

        if (!IsVisible || Text == null || _font == null)
            return;

        Vector2 fontSize = _font.SpriteFont.MeasureString(Text);
        float fontScale = 1f;
        if (fontSize.X > 0 && fontSize.Y > 0)
        {
            Vector2 textBounds = (Bounds.Size - new Point(FontMargin)).ToVector2();
            fontScale = Math.Min(textBounds.X / fontSize.X, textBounds.Y / fontSize.Y);
        }

        float fontY = Bounds.Center.Y - (fontSize.Y * fontScale / 2f);

        float fontX = Bounds.Left + FontMargin;
        if (Align == TextAlign.Center)
            fontX = Bounds.Center.X - (fontSize.X * fontScale / 2f);
        else if (Align == TextAlign.Right)
            fontX = Bounds.Right - fontSize.X * fontScale - FontMargin;
        
        Vector2 fontPos = new Vector2(fontX, fontY);
        _font.DrawScaledToFit(Text, fontPos, (Bounds.Size - new Point(FontMargin)).ToVector2(), Color, batch);
    }
}