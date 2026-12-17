
using UnityEngine;

public static class ProgressionSaveManager
{
    private static string GetSaveKey(string playerId)
    {
        return "PlayerProgression_" + playerId;
    }

    // Save player progression.
    public static void Save(string playerId, PlayerProgressionData data)
    {
        if (string.IsNullOrWhiteSpace(playerId) || data == null)
        {
            Debug.LogError(
                "Cannot save progression: Invalid player ID or data."
            );
            return;
        }

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(GetSaveKey(playerId), json);
        PlayerPrefs.Save();

        Debug.Log("Player progression saved successfully.");
    }

    // Load existing player progression.
    // Returns null if no save exists.
    public static PlayerProgressionData Load(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            Debug.LogError(
                "Cannot load progression: Invalid player ID."
            );
            return null;
        }

        string key = GetSaveKey(playerId);

        if (!PlayerPrefs.HasKey(key))
        {
            Debug.Log("No saved progression found.");
            return null;
        }

        string json = PlayerPrefs.GetString(key);

        PlayerProgressionData data =
            JsonUtility.FromJson<PlayerProgressionData>(json);

        if (data == null)
        {
            Debug.LogError("Failed to load progression data.");
            return null;
        }

        Debug.Log("Player progression loaded successfully.");

        return data;
    }

    // Delete a specific player's progression.
    public static void DeleteSave(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            Debug.LogError("Cannot delete save: Invalid player ID.");
            return;
        }

        string key = GetSaveKey(playerId);

        if (PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();

            Debug.Log("Player progression deleted successfully.");
        }
        else
        {
            Debug.Log("No progression save found to delete.");
        }
    }
}
