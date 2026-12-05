public static class EntityRenderers
{
    static EntityRenderers() { }

    public static readonly IEntityRenderer DEFAULT = BuiltInRegistries.ENTITY_RENDERERS.Register(
        Identifier.fromDefaultNamespace("default"),
        new DefaultRenderer()
    );

    public static void Register() { }
}