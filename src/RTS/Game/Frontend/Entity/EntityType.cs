using System;

public abstract class EntityType
{
    protected readonly EntityCategory category;
    protected readonly bool serialize;
    protected readonly IEntityRenderer renderer;

    protected EntityType(EntityCategory category, bool serialize, IEntityRenderer renderer)
    {
        this.category = category;
        this.serialize = serialize;
        this.renderer = renderer;
    }
}

public class EntityType<T> : EntityType where T : Entity
{
    protected readonly Func<ServerLevel, T> _factory;

    public T Create(ServerLevel level)
    {
        T entity = _factory(level);
        level.AddFreshEntity(entity);
        return entity;
    }

    public EntityType(Func<ServerLevel, T> factory, EntityCategory category, bool serialize = true, IEntityRenderer renderer = null)
        : base(category, serialize, renderer ?? EntityRenderers.DEFAULT)
    {
        _factory = factory;
    }

    public class Builder
    {
        private readonly Func<ServerLevel, T> _factory;
        private readonly EntityCategory _category;

        private bool serialize = true;
        private IEntityRenderer renderer = EntityRenderers.DEFAULT;

        private Builder(Func<ServerLevel, T> factory, EntityCategory category)
        {
            _factory = factory;
            _category = category;
        }

        public static Builder Of(Func<ServerLevel, T> factory, EntityCategory category)
        {
            return new Builder(factory, category);
        }

        public Builder NoSave()
        {
            serialize = false;
            return this;
        }

        public Builder WithRenderer(IEntityRenderer renderer)
        {
            this.renderer = renderer;
            return this;
        }

        public EntityType<T> Build() =>
            new EntityType<T>(
                _factory,
                _category,
                serialize
            );
    }
}