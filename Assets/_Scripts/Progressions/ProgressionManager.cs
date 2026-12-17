
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    private PlayerProgressionData localPlayerData;

    public PlayerProgressionData LocalPlayerData => localPlayerData;

    private void Awake()
    {
        localPlayerData = ProgressionSaveManager.Load(
            PlayerProfile.PlayerId
        );

        if (localPlayerData == null)
        {
            localPlayerData = new PlayerProgressionData();
        }
    }

    public PlayerProgressionData GetLocalPlayerData()
    {
        return localPlayerData;
    }

    public void ApplyAuthoritativeMatchResult(
        float newRP,
        int newMatchesPlayed,
        RankedMatchOutcome outcome)
    {
        if (localPlayerData == null)
        {
            Debug.LogError("Local progression data missing!");
            return;
        }

        if (newMatchesPlayed != localPlayerData.RankedMatchesPlayed + 1)
        {
            Debug.LogWarning("Invalid ranked match count received!");
            return;
        }

        localPlayerData.CurrentRP = newRP;

        localPlayerData.HighestRP = Mathf.Max(
            localPlayerData.HighestRP,
            newRP
        );

        PlayerRank rankFromRP = RankSystem.GetRank(
            localPlayerData.HighestRP
        );

        if ((int)rankFromRP > (int)localPlayerData.HighestRank)
        {
            localPlayerData.HighestRank = rankFromRP;
        }

        if (newMatchesPlayed <= 10)
        {
            localPlayerData.ProvisionalMatches++;
        }

        localPlayerData.RankedMatchesPlayed = newMatchesPlayed;

        switch (outcome)
        {
            case RankedMatchOutcome.Win:
                localPlayerData.Wins++;
                break;

            case RankedMatchOutcome.Loss:
                localPlayerData.Losses++;
                break;

            case RankedMatchOutcome.Draw:
                localPlayerData.Draws++;
                break;
        }

        ProgressionSaveManager.Save(
            PlayerProfile.PlayerId,
            localPlayerData
        );

        Debug.Log(
            $"Progression saved | RP: {newRP} | " +
            $"Matches: {newMatchesPlayed} | " +
            $"Outcome: {outcome}"
        );
    }
}

public enum RankedMatchOutcome
{
    Win,
    Loss,
    Draw
}
