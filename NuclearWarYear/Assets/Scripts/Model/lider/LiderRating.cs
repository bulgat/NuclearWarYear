public class LiderRating
{
    public int OwnRating { get; private set; }
    public int FiendRating { get; private set; }

    public LiderRating(int ownRating, int fiendRating)
    {
        OwnRating = ownRating;
        fiendRating = fiendRating;
    }
}