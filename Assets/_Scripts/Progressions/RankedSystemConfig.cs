
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "RankedSystemConfig",
    menuName = "Chalk-Chalk/Ranked System Config"
)]
public class RankedSystemConfig : ScriptableObject
{
    [Serializable]
    public class RankDefinition
    {
        [Tooltip("Is rank ka internal name. Isse game rank ko identify karta hai.")]
        public PlayerRank rank;

        [Tooltip("Game UI mein player ko dikhne wala rank name.")]
        public string displayName;

        [Tooltip("Itne RP par player is rank mein enter karega.")]
        public int minimumRP;

        [Tooltip("Is rank ke UI text aur progress bar ka colour.")]
        public Color rankColor = Color.white;
    }

    [Header("General Settings")]

    [Tooltip("Naye player ko ranked system mein shuru mein kitne RP milenge.")]
    [Min(0)]
    public int startingRP = 1000;

    [Tooltip("Player ke RP ki sabse kam allowed value. RP isse neeche nahi jayega.")]
    [Min(0)]
    public int minimumRP = 0;


    [Header("Elo Settings")]

    [Tooltip("Player ke pehle kitne ranked matches provisional (calibration) matches honge.")]
    [Min(1)]
    public int provisionalMatches = 10;

    [Tooltip("Provisional matches ke dauran RP kitni tezi se change hoga. Higher value = bigger RP changes.")]
    [Min(1)]
    public int provisionalKFactor = 32;

    [Tooltip("Provisional matches complete hone ke baad RP change ki speed. Lower value = more stable RP.")]
    [Min(1)]
    public int normalKFactor = 24;

    [Tooltip("Elo calculation mein player aur opponent ke RP difference ko divide karne wali value. Higher value = RP difference ka kam impact.")]
    [Min(1)]
    public int eloDivisor = 400;


    [Header("Rank Definitions")]

    [Tooltip("Yahan game ke saare ranks define hote hain. Har rank ka minimum RP, display name aur colour set kar sakte ho.")]
    public List<RankDefinition> ranks = new List<RankDefinition>()
    {
        new RankDefinition
        {
            rank = PlayerRank.ChalkDust,
            displayName = "Chalk Dust",
            minimumRP = 0,
            rankColor = Color.gray
        },
        new RankDefinition
        {
            rank = PlayerRank.Scribbler,
            displayName = "Scribbler",
            minimumRP = 800,
            rankColor = new Color(0.45f, 0.8f, 0.65f)
        },
        new RankDefinition
        {
            rank = PlayerRank.Sketcher,
            displayName = "Sketcher",
            minimumRP = 1000,
            rankColor = new Color(0.3f, 0.75f, 1f)
        },
        new RankDefinition
        {
            rank = PlayerRank.Draftsman,
            displayName = "Draftsman",
            minimumRP = 1200,
            rankColor = new Color(0.65f, 0.55f, 1f)
        },
        new RankDefinition
        {
            rank = PlayerRank.Illustrator,
            displayName = "Illustrator",
            minimumRP = 1400,
            rankColor = new Color(1f, 0.55f, 0.8f)
        },
        new RankDefinition
        {
            rank = PlayerRank.ChalkMaster,
            displayName = "Chalk Master",
            minimumRP = 1600,
            rankColor = new Color(1f, 0.65f, 0.25f)
        },
        new RankDefinition
        {
            rank = PlayerRank.Legend,
            displayName = "Chalk-Chalk Legend",
            minimumRP = 1800,
            rankColor = new Color(1f, 0.78f, 0.25f)
        }
    };

    public RankDefinition GetDefinition(PlayerRank rank)
    {
        return ranks.Find(x => x.rank == rank);
    }
}
