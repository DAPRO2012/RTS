public class Structure : BoundingBoxGetter
{
    private readonly AABB bb = new(0, 0, 0, 0);
    public AABB GetBoundingBox() =>
        bb;

    public virtual bool CanSurvive(ServerLevel level, WorldPos position) => true;
}