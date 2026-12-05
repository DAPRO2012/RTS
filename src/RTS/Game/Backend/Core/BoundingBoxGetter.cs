public interface BoundingBoxGetter
{
    public AABB GetBoundingBox();

    public class Empty : BoundingBoxGetter
    {
        private static readonly AABB bb = new (0, 0, 0, 0);
        public AABB GetBoundingBox() =>
            bb;
    }
}