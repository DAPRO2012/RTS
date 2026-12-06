using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

public class Screen : IElement
{
    protected readonly ScreenManager _manager;
    protected readonly UIRenderer _renderer;

    public readonly TextElement Title = new TextElement();

    protected readonly List<IElement> _widgets = [];
    protected void AddWidget(IElement widget) => _widgets.Add(widget);

    public Screen(string title, ContentManager content, ScreenManager manager, UIRenderer renderer)
    {
        Title.Text = title;
        _manager = manager;
        _renderer = renderer;
    }

    public virtual void DrawTitle(SpriteBatch sb, UIRenderer renderer)
    {
        if (Title.Text != null)
            Title.Draw(sb, _renderer);
    }
    public virtual void DrawWidgets(GameTime gt, SpriteBatch sb) =>
        _widgets.ForEach(w => w.Draw(gt, sb));
    public virtual void DrawBackground(GameTime gt, SpriteBatch sb) { }
    public virtual void Update(GameTime gameTime) =>
        _widgets.ForEach(w => w.Update(gameTime));

    public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        DrawBackground(gameTime, spriteBatch);
        DrawWidgets(gameTime, spriteBatch);
        DrawTitle(spriteBatch, _renderer);
    }

    public void Open() => _manager.Push(this);
}