using System.Collections.Generic;
using System.Linq;

public class UIRouter
{
    public List<UIElement> Elements;

    public UIRouter(List<UIElement> elements)
    {
        Elements = elements;
    }

    public bool Route() =>
        RouteChildren(Elements);

    protected bool RouteChildren(List<UIElement> children)
    {
        for (int childIndex = children.Count - 1; childIndex >= 0; childIndex--)
        {
            UIElement child = children[childIndex];

            if (!child.IsVisible || !child.IsEnabled)
                continue;

            if (RouteChildren(child.Children))
                return true;
            if (child.HandlePointerPressed())
                return true;
        }
        return false;
    }
}