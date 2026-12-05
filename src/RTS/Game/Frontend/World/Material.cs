public class Material : BoundingBoxGetter
{
    private readonly AABB bb = new(0, 0, 0, 0);
    public AABB GetBoundingBox() =>
        bb;
}