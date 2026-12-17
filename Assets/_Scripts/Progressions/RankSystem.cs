
using UnityEngine;

public enum PlayerRank
{
    ChalkDust,
    Scribbler,
    Sketcher,
    Draftsman,
    Illustrator,
    ChalkMaster,
    Legend
}

public enum RankLevel
{
    III,
    II,
    I
}

public static class RankSystem
{
    private static RankedSystemConfig config;

    public static void Initialize(RankedSystemConfig rankedConfig)
    {
        config = rankedConfig;

        if (config == null)
            Debug.LogError("RankedSystemConfig is missing!");
    }

    public static PlayerRank GetRank(float rp)
    {
        if (config == null || config.ranks.Count == 0)
            return PlayerRank.ChalkDust;

        rp = Mathf.Max(config.minimumRP, rp);

        PlayerRank result = config.ranks[0].rank;
        int highestMinimum = int.MinValue;

        foreach (var rank in config.ranks)
        {
            if (rp >= rank.minimumRP &&
                rank.minimumRP >= highestMinimum)
            {
                highestMinimum = rank.minimumRP;
                result = rank.rank;
            }
        }

        return result;
    }

    public static RankLevel GetRankLevel(float rp)
    {
        PlayerRank rank = GetRank(rp);

        if (rank == PlayerRank.Legend)
            return RankLevel.I;

        if (config == null)
            return RankLevel.III;

        var current = config.GetDefinition(rank);

        if (current == null)
            return RankLevel.III;

        int nextMinimum = GetNextRankMinimumRP(rank);

        if (nextMinimum == int.MaxValue)
            return RankLevel.I;

        float range = nextMinimum - current.minimumRP;

        if (range <= 0)
            return RankLevel.III;

        float position = Mathf.Clamp(
            rp - current.minimumRP,
            0f,
            range - 0.001f
        );

        float divisionSize = range / 3f;

        if (position < divisionSize)
            return RankLevel.III;

        if (position < divisionSize * 2f)
            return RankLevel.II;

        return RankLevel.I;
    }

    public static Color GetRankColor(PlayerRank rank)
    {
        if (config == null)
            return Color.white;

        var definition = config.GetDefinition(rank);

        return definition != null
            ? definition.rankColor
            : Color.white;
    }

    public static string GetRankDisplayName(float rp)
    {
        PlayerRank rank = GetRank(rp);

        if (config == null)
            return rank.ToString();

        var definition = config.GetDefinition(rank);

        string displayName = definition != null
            ? definition.displayName
            : rank.ToString();

        if (rank == PlayerRank.Legend)
            return displayName;

        return displayName + " " + GetRankLevel(rp);
    }

    public static float GetProgressWithinRank(float rp)
    {
        PlayerRank rank = GetRank(rp);

        if (config == null)
            return 0f;

        var current = config.GetDefinition(rank);

        if (current == null)
            return 0f;

        int nextMinimum = GetNextRankMinimumRP(rank);

        if (nextMinimum == int.MaxValue)
            return 1f;

        return Mathf.Clamp01(
            (rp - current.minimumRP) /
            (nextMinimum - current.minimumRP)
        );
    }

    public static float GetRPToNextRank(float rp)
    {
        int nextMinimum = GetNextRankMinimumRP(GetRank(rp));

        if (nextMinimum == int.MaxValue)
            return 0f;

        return Mathf.Max(0f, nextMinimum - rp);
    }

    private static int GetNextRankMinimumRP(PlayerRank currentRank)
    {
        if (config == null)
            return int.MaxValue;

        var current = config.GetDefinition(currentRank);

        if (current == null)
            return int.MaxValue;

        int nextMinimum = int.MaxValue;

        foreach (var rank in config.ranks)
        {
            if (rank.minimumRP > current.minimumRP &&
                rank.minimumRP < nextMinimum)
            {
                nextMinimum = rank.minimumRP;
            }
        }

        return nextMinimum;
    }
}
