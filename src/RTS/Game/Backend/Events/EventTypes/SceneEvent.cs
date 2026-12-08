public abstract class SceneEvent : Event
{
    public Scene GetScene() => Scene.Get();
    public void SetScene(Identifier id) => Scene.Set(id);

}

public class SceneChangeEvent(Scene to) : SceneEvent
{
    private readonly Scene _changeTo = to;
    public Scene GetChangingToScene() => _changeTo;
}