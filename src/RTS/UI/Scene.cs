using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public abstract class Scene
{
    //Handling
    private static Scene _currScene = null;
    private static Pipeline<SceneChangeEvent> _sceneChangePipeline = new Pipeline<SceneChangeEvent>()
        .WithStep(e => Main.EVENT_BUS.Publish(e))
        .WithStep(e =>
        {
            if (e.IsEventEnding())
                return;

            _currScene = e.GetChangingToScene();
            _currScene.OnActivated();
        });

    public static void Set(Identifier id) =>
        _sceneChangePipeline.Run(new SceneChangeEvent(BuiltInRegistries.SCENES.Get(id)));
    public static Scene Get() => _currScene;

    public static void UpdateScene(GameTime gameTime)
    {
        if (_currScene is null)
            return;

        _currScene.Update(gameTime);
        _currScene.ScreenManager.Update(gameTime);
    }

    public static void DrawScene(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (_currScene is null)
            return;

        _currScene.Draw(gameTime, spriteBatch);
        _currScene.ScreenManager.Draw(gameTime, spriteBatch);
    }

    //Scene Logic
    protected ScreenManager ScreenManager { get; } = new();

    public Scene(ContentManager content)
    {
        Initialize(content);
    }

    public virtual void OnActivated() { }

    public abstract void Initialize(ContentManager content);
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
}