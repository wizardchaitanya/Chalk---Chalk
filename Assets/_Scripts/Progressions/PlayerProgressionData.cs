
using System;
using UnityEngine;

[Serializable]
public class PlayerProgressionData
{
    // Current and highest rating
    public float CurrentRP = 1000f;
    public float HighestRP = 1000f;

    // Current and highest rank
    public PlayerRank HighestRank = PlayerRank.Sketcher;

    // Ranked statistics
    public int Wins = 0;
    public int Losses = 0;
    public int Draws = 0;
    public int RankedMatchesPlayed = 0;

    // Fair-play and calibration tracking
    public int AbandonCount = 0;
    public int ProvisionalMatches = 0;

    // Automatically calculated current rank
    public PlayerRank CurrentRank =>
        RankSystem.GetRank(CurrentRP);

    // Automatically calculated current rank level
    public RankLevel CurrentRankLevel =>
        RankSystem.GetRankLevel(CurrentRP);
}
