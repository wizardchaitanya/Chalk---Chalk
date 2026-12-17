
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
    public static PlayerRank GetRank(float rp)
    {
        rp = Mathf.Max(0f, rp);

        if (rp >= 1800f) return PlayerRank.Legend;
        if (rp >= 1600f) return PlayerRank.ChalkMaster;
        if (rp >= 1400f) return PlayerRank.Illustrator;
        if (rp >= 1200f) return PlayerRank.Draftsman;
        if (rp >= 1000f) return PlayerRank.Sketcher;
        if (rp >= 800f) return PlayerRank.Scribbler;

        return PlayerRank.ChalkDust;
    }

    public static RankLevel GetRankLevel(float rp)
    {
        rp = Mathf.Max(0f, rp);

        PlayerRank rank = GetRank(rp);

        // Legend has no levels.
        if (rank == PlayerRank.Legend)
            return RankLevel.I;

        // Chalk Dust: 0–266, 267–533, 534–799
        if (rank == PlayerRank.ChalkDust)
        {
            if (rp < 267f) return RankLevel.III;
            if (rp < 534f) return RankLevel.II;

            return RankLevel.I;
        }

        // Calculate the starting RP of the rank.
        int rankStart = 800 + (((int)rank - 1) * 200);

        float position = rp - rankStart;

        if (position < 67f) return RankLevel.III;
        if (position < 134f) return RankLevel.II;

        return RankLevel.I;
    }
}
