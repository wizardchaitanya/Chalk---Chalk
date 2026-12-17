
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
        // Initialize RankSystem first.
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

        // Create a new profile if no save exists.
        if (localPlayerData == null)
        {
            CreateNewProfile();
        }

        Debug.Log(
            "Progression initialized | Player ID: " +
            PlayerProfile.PlayerId +
            " | RP: " + localPlayerData.CurrentRP
        );
    }

    private void CreateNewProfile()
    {
        if (rankedConfig == null)
        {
            Debug.LogError(
                "Cannot create new profile: RankedSystemConfig is missing!"
            );

            localPlayerData = new PlayerProgressionData();
            return;
        }

        int startingRP = rankedConfig.startingRP;

        localPlayerData = new PlayerProgressionData
        {
            CurrentRP = startingRP,
            HighestRP = startingRP,
            HighestRank = RankSystem.GetRank(startingRP)
        };

        // Immediately save the new profile.
        ProgressionSaveManager.Save(
            PlayerProfile.PlayerId,
            localPlayerData
        );

        Debug.Log(
            "New progression profile created | Starting RP: " +
            startingRP
        );
    }

    public PlayerProgressionData GetLocalPlayerData()
    {
        return localPlayerData;
    }

    // Testing tool: Delete current player's saved progression.
    [ContextMenu("Delete Current Player Progression")]
    private void DeleteCurrentPlayerProgression()
    {
        ProgressionSaveManager.DeleteSave(PlayerProfile.PlayerId);

        Debug.Log(
            "Current player's progression save deleted. " +
            "Restart Play Mode to create a fresh profile."
        );
    }

    public void ApplyAuthoritativeMatchResult(
        float newRP,
        int newMatchesPlayed,
        RankedMatchOutcome outcome)
    {
        if (rankedConfig == null)
        {
            Debug.LogError(
                "Cannot apply ranked result: Configuration is missing!"
            );
            return;
        }

        if (localPlayerData == null)
        {
            Debug.LogError("Local progression data is missing!");
            return;
        }

        // Validate received RP.
        if (newRP < rankedConfig.minimumRP ||
            float.IsNaN(newRP) ||
            float.IsInfinity(newRP))
        {
            Debug.LogWarning("Invalid RP received!");
            return;
        }

        // Validate match count.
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

        // Save updated progression.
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

    [ContextMenu("DEBUG - Check Ranked Profile")]
    private void DebugRankedProfile()
    {
        Debug.Log("========== RANKED PROFILE CHECK ==========");

        Debug.Log("Player ID: " + PlayerProfile.PlayerId);

        Debug.Log("Config Asset: " +
            (rankedConfig != null ? rankedConfig.name : "NULL"));

        if (rankedConfig != null)
            Debug.Log("Configured Starting RP: " + rankedConfig.startingRP);

        Debug.Log("Save Exists: " +
            PlayerPrefs.HasKey("PlayerProgression_" + PlayerProfile.PlayerId));

        Debug.Log("Loaded Current RP: " +
            (localPlayerData != null ? localPlayerData.CurrentRP.ToString() : "NULL"));

        Debug.Log("==========================================");
    }
}



public enum RankedMatchOutcome
{
    Win,
    Loss,
    Draw
}
