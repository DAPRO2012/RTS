using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class StretchableElement : UIElement
{
    public Identifier SideTexture;
    public Identifier CornerTexture;
    public Identifier CenterTexture;

    public Color BorderColor = Color.White;
    public int BorderSize = 2;

    public Point CornerSize => new Point(BorderSize, BorderSize);
    public Point SideSize => new Point(BorderSize, BorderSize);
    public Point CenterSize => new Point(
        Math.Max(0, Bounds.Width - (BorderSize * 2)),
        Math.Max(0, Bounds.Height - (BorderSize * 2))
    );

    public override void Draw(SpriteBatch batch, UIRenderer renderer)
    {
        if (!IsVisible)
            return;

        Point cornerSize = CornerSize;
        Point sideSize = SideSize;
        Point centerSize = CenterSize;

        int left = Bounds.X;
        int top = Bounds.Y;
        int right = Bounds.Right;
        int bottom = Bounds.Bottom;

        if (centerSize.X > 0 && centerSize.Y > 0)
        {
            Rectangle center = new Rectangle(left + sideSize.X, top + sideSize.Y, centerSize.X, centerSize.Y);
            renderer.Texture(batch, CenterTexture, center, BackgroundColor);
        }

        Rectangle cornerTL = new Rectangle(left, top, cornerSize.X, cornerSize.Y);
        Rectangle cornerTR = new Rectangle(right - cornerSize.X, top, cornerSize.X, cornerSize.Y);
        Rectangle cornerBR = new Rectangle(right - cornerSize.X, bottom - cornerSize.Y, cornerSize.X, cornerSize.Y);
        Rectangle cornerBL = new Rectangle(left, bottom - cornerSize.Y, cornerSize.X, cornerSize.Y);

        renderer.Texture(batch, CornerTexture, cornerTL, BorderColor, 0f);
        renderer.Texture(batch, CornerTexture, cornerTR, BorderColor, MathHelper.ToRadians(90));
        renderer.Texture(batch, CornerTexture, cornerBR, BorderColor, MathHelper.ToRadians(180));
        renderer.Texture(batch, CornerTexture, cornerBL, BorderColor, MathHelper.ToRadians(270));

        int sideWidthSpan = Math.Max(0, Bounds.Width - (sideSize.X * 2));
        int sideHeightSpan = Math.Max(0, Bounds.Height - (sideSize.Y * 2));

        if (sideHeightSpan > 0 && sideSize.X > 0)
        {
            Rectangle sideLeft = new Rectangle(left, top + sideSize.Y, sideSize.X, sideHeightSpan);
            Rectangle sideRight = new Rectangle(right - sideSize.X, top + sideSize.Y, sideSize.X, sideHeightSpan);

            renderer.Texture(batch, SideTexture, sideLeft, BorderColor, 0f);
            renderer.Texture(batch, SideTexture, sideRight, BorderColor, MathHelper.ToRadians(180));
        }

        if (sideWidthSpan > 0 && sideSize.Y > 0)
        {
            int rotatedOffset = (sideWidthSpan - sideSize.Y) / 2;
            Rectangle sideTop = new Rectangle(
                left + sideSize.X + rotatedOffset,
                top - rotatedOffset,
                sideSize.Y,
                sideWidthSpan);
            Rectangle sideBottom = new Rectangle(
                left + sideSize.X + rotatedOffset,
                bottom - sideSize.Y - rotatedOffset,
                sideSize.Y,
                sideWidthSpan);

            renderer.Texture(batch, SideTexture, sideTop, BorderColor, MathHelper.ToRadians(90));
            renderer.Texture(batch, SideTexture, sideBottom, BorderColor, MathHelper.ToRadians(270));
        }

        foreach (var child in Children)
            child.Draw(batch, renderer);
    }
}