public class Ground : BoundingBoxGetter
{
    public float Friction { get; private set; } = 15f;
    private readonly AABB bb = new(0, 0, 0, 0);
    public AABB GetBoundingBox() =>
        bb;
}