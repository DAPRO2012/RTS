using Microsoft.Xna.Framework.Input;

public class KeyBinding : IBind
{
    public Identifier Id { get; }
    public Keys BoundKey { get; set; }
    
    public bool IsDown { get; private set; }
    public bool WasPressed { get; private set; }
    public bool WasReleased { get; private set; }
    private int pressCount;

    public KeyBinding(Identifier id, Keys defaultKey)
    {
        Id = id;
        BoundKey = defaultKey;
    }

    public void Update((KeyboardState keyboard, MouseState mouse) states)
    {
        bool currentlyDown = states.keyboard.IsKeyDown(BoundKey);

        WasPressed = currentlyDown && !IsDown;
        WasReleased = !currentlyDown && IsDown;

        if (WasPressed)
            pressCount++;

        IsDown = currentlyDown;
    }

    public bool ConsumeClick()
    {
        if (pressCount <= 0)
            return false;

        pressCount--;
        return true;
    }
}