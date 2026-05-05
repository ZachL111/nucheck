using Nucheck;

public static class PolicyTests
{
    public static void Run()
    {
        var signalcase_1 = new Signal(53, 107, 9, 8, 11);
        if (Policy.Score(signalcase_1) != 205) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_1) != "accept") throw new Exception("decision mismatch");
        var signalcase_2 = new Signal(94, 76, 27, 21, 10);
        if (Policy.Score(signalcase_2) != 123) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_2) != "review") throw new Exception("decision mismatch");
        var signalcase_3 = new Signal(91, 98, 9, 9, 4);
        if (Policy.Score(signalcase_3) != 223) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_3) != "accept") throw new Exception("decision mismatch");
    }
}
