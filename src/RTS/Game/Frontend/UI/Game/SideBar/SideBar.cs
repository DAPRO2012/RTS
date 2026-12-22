using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using RTS;

public class SideBar : StretchableElement
{
    public const int MENU_PADDING = 10;

    // protected AnchorLayout MenuLayout = new AnchorLayout(
    //     new Vector2(0.8f, 0.6f),
    //     new Vector2(1f, 1f),
    //     new Vector2(-MENU_PADDING),
    //     new Vector2(-MENU_PADDING)
    // );

    // public PlaceMenu PlaceMenu = new PlaceMenu()
    // {
    //     BackgroundColor = Color.Black
    // };

    public List<UIElement> Tools { get; private set; } = [];

    public void AddTool(UIElement tool)
    {
        Tools.Add(tool);
        Children.Add(tool);
    }

    public SideBar()
    {
        // PlaceMenu.Layout = MenuLayout;
        // Children.Add(PlaceMenu);
    }

    public override void Arrange(Rectangle parentBounds)
    {
        base.Arrange(parentBounds);
        // PlaceMenu.Arrange(parentBounds);

        if (Tools.Count == 0)
            return;

        int toolAreaSize = Math.Min(Bounds.Width, Bounds.Height);
        Rectangle toolArea = new(Bounds.X, Bounds.Y, toolAreaSize, toolAreaSize);
        int gap = Tools.Count > 1 ? Math.Max(1, toolAreaSize / 20) : 0;
        int toolSize = Math.Min(
            (int)(toolAreaSize * 0.75f),
            (toolAreaSize - gap * (Tools.Count - 1)) / Tools.Count
        );
        int totalHeight = toolSize * Tools.Count + gap * (Tools.Count - 1);
        int x = (toolAreaSize - toolSize) / 2;
        int y = (toolAreaSize - totalHeight) / 2;

        foreach (UIElement tool in Tools)
        {
            tool.Layout = new AnchorLayout(
                Vector2.Zero,
                Vector2.Zero,
                new Vector2(x, y),
                new Vector2(x + toolSize, y + toolSize)
            );
            tool.Arrange(toolArea);
            y += toolSize + gap;
        }
    }
}