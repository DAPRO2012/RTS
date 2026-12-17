using Microsoft.Xna.Framework;
using RTS;

public class SideBar : StretchableElement
{
    public const int MENU_PADDING = 10;
    protected AnchorLayout MenuLayout = new AnchorLayout(
        new Vector2(0.8f, 0.6f),
        new Vector2(1f, 1f),
        new Vector2(-MENU_PADDING),
        new Vector2(-MENU_PADDING)
    );

    public PlaceMenu PlaceMenu = new PlaceMenu()
    {
        BackgroundColor = Color.Black
    };

    public SideBar()
    {
        PlaceMenu.Layout = MenuLayout;
        Children.Add(PlaceMenu);
    }

    public override void Arrange(Rectangle parentBounds)
    {
        base.Arrange(parentBounds);
        PlaceMenu.Arrange(parentBounds);
    }
}