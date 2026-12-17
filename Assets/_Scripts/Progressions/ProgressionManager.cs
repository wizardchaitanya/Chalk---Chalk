
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    [Header("Ranked System Configuration")]
    [SerializeField] private RankedSystemConfig rankedConfig;

    private PlayerProgressionData localPlayerData;

    public PlayerProgressionData LocalPlayerData => localPlayerData;

    public RankedSystemConfig RankedConfig => rankedConfig;

    private void Awake()
    {
        // Initialize rank system before loading or using rank data.
        if (rankedConfig == null)
        {
            Debug.LogError(
                "RankedSystemConfig is not assigned to ProgressionManager!"
            );
        }
        else
        {
            RankSystem.Initialize(rankedConfig);
        }

        // Load existing progression.
        localPlayerData = ProgressionSaveManager.Load(
            PlayerProfile.PlayerId
        );

        // Create a new profile only if no save exists.
        if (localPlayerData == null)
        {
            if (rankedConfig != null)
            {
                int startingRP = rankedConfig.startingRP;

                localPlayerData = new PlayerProgressionData
                {
                    CurrentRP = startingRP,
                    HighestRP = startingRP,
                    HighestRank = RankSystem.GetRank(startingRP)
                };
            }
            else
            {
                // Fallback to the data class defaults.
                localPlayerData = new PlayerProgressionData();

                Debug.LogWarning(
                    "Using default progression values because config is missing."
                );
            }
        }

        Debug.Log(
            "Progression loaded | RP: " +
            localPlayerData.CurrentRP
        );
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
        if (rankedConfig == null)
        {
            Debug.LogError(
                "Cannot apply ranked result: configuration is missing!"
            );
            return;
        }

        if (localPlayerData == null)
        {
            Debug.LogError("Local progression data missing!");
            return;
        }

        // Validate received result.
        if (newRP < rankedConfig.minimumRP ||
            float.IsNaN(newRP) ||
            float.IsInfinity(newRP))
        {
            Debug.LogWarning("Invalid RP received!");
            return;
        }

        if (newMatchesPlayed !=
            localPlayerData.RankedMatchesPlayed + 1)
        {
            Debug.LogWarning(
                "Invalid ranked match count received!"
            );
            return;
        }

        // Update current RP.
        localPlayerData.CurrentRP = newRP;

        // Update highest RP.
        localPlayerData.HighestRP = Mathf.Max(
            localPlayerData.HighestRP,
            newRP
        );

        // Update highest rank.
        PlayerRank rankFromRP = RankSystem.GetRank(
            localPlayerData.HighestRP
        );

        if ((int)rankFromRP > (int)localPlayerData.HighestRank)
        {
            localPlayerData.HighestRank = rankFromRP;
        }

        // Update provisional match count.
        if (newMatchesPlayed <= rankedConfig.provisionalMatches)
        {
            localPlayerData.ProvisionalMatches++;
        }

        // Update total ranked matches.
        localPlayerData.RankedMatchesPlayed = newMatchesPlayed;

        // Update match record.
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

        // Save progression locally.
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
