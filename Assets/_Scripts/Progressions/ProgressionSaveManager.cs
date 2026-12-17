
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
            Debug.LogError("Cannot save progression: Invalid player ID or data.");
            return;
        }

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(GetSaveKey(playerId), json);
        PlayerPrefs.Save();

        Debug.Log("Player progression saved successfully.");
    }

    // Load player progression.
    public static PlayerProgressionData Load(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            Debug.LogError("Cannot load progression: Invalid player ID.");
            return new PlayerProgressionData();
        }

        string key = GetSaveKey(playerId);

        if (!PlayerPrefs.HasKey(key))
        {
            return new PlayerProgressionData();
        }

        string json = PlayerPrefs.GetString(key);

        PlayerProgressionData data = JsonUtility.FromJson<PlayerProgressionData>(json);

        return data ?? new PlayerProgressionData();
    }

    // Delete player progression.
    public static void DeleteSave(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
            return;

        string key = GetSaveKey(playerId);

        if (PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}
