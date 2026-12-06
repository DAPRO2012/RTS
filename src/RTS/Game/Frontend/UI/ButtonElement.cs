using System;

public class ButtonElement : UIElement
{
    public event EventHandler Clicked;

    public override bool HandlePointerPressed()
    {
        if (!Bounds.Contains(InputManager.Instance.MousePosition) ||
        !InputManager.Instance.LeftClick.WasPressed)
        return false;

        Clicked?.Invoke(this, EventArgs.Empty);
        return true;
    }
}