using UnityEngine;

public static class RunStats
{
    public static int coinsCollected;
    public static int gemsCollected;
    public static int runScore;
    public static string lastGameplayScene = "desertRun";

    public static void ResetRun()
    {
        coinsCollected = 0;
        gemsCollected = 0;
        runScore = 0;
    }

    public static void AddCoin(int amount = 1)
    {
        coinsCollected += amount;
    }

    public static void AddGem(int amount = 1)
    {
        gemsCollected += amount;
    }

    public static void AddScore(int amount = 1)
    {
        runScore += amount;
    }
}