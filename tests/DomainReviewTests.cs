using Nucheck;

public static class DomainReviewTests
{
    public static void Run()
    {
        var item = new DomainReview(41, 43, 25, 52);
        if (DomainReviewLens.Score(item) != 102) throw new Exception("domain score mismatch");
        if (DomainReviewLens.Lane(item) != "hold") throw new Exception("domain lane mismatch");
    }
}
