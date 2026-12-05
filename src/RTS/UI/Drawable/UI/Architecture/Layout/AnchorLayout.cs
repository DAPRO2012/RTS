using Microsoft.Xna.Framework;

public sealed record AnchorLayout(
    Vector2 Min,
    Vector2 Max,
    Vector2 OffsetMin,
    Vector2 OffsetMax) : ILayout
{
    public Rectangle Arrange(Rectangle parent)
    {
        int left = parent.X + (int)(parent.Width * Min.X) + (int)OffsetMin.X;
        int top = parent.Y + (int)(parent.Height * Min.Y) + (int)OffsetMin.Y;
        int right = parent.X + (int)(parent.Width * Max.X) + (int)OffsetMax.X;
        int bottom = parent.Y + (int)(parent.Height * Max.Y) + (int)OffsetMax.Y;

        return new Rectangle(left, top, right - left, bottom - top);
    }
}