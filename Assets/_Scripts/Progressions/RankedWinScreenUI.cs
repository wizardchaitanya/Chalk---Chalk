
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class RankedWinScreenUI : MonoBehaviour
{
    public static RankedWinScreenUI Instance;

    [Header("Result")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text resultSubtitle;

    [Header("RP Information")]
    [SerializeField] private TMP_Text rpChangeText;
    [SerializeField] private TMP_Text totalRPText;

    [Header("Rank Information")]
    [SerializeField] private TMP_Text rankText;

    private ProgressionManager progressionManager;

    private readonly Color victoryColor =
        new Color(0.2f, 0.9f, 0.5f);

    private readonly Color defeatColor =
        new Color(1f, 0.3f, 0.3f);

    private readonly Color goldColor =
        new Color(1f, 0.78f, 0.25f);

    private float previousRP;

    private bool previousRPReceived;

    private void Awake()
    {
        Instance = this;
        progressionManager = FindObjectOfType<ProgressionManager>();
    }

    public void SetPreviousRP(float rp)
    {
        previousRP = rp;
        previousRPReceived = true;
    }


    public void ShowResult(ulong winnerClientId)
    {
        Debug.Log("SHOW RESULT METHOD CALLED!");

        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("NetworkManager is NULL!");
            return;
        }

        if (progressionManager == null)
            progressionManager = FindObjectOfType<ProgressionManager>();

        if (progressionManager == null)
        {
            Debug.LogError("ProgressionManager NOT FOUND!");
            return;
        }

        PlayerProgressionData data =
            progressionManager.GetLocalPlayerData();

        if (data == null)
        {
            Debug.LogError("Player progression data is NULL!");
            return;
        }

        bool won =
            NetworkManager.Singleton.LocalClientId == winnerClientId;

        Debug.Log("Local player won: " + won);
        Debug.Log("Current RP: " + data.CurrentRP);
        Debug.Log("Previous RP: " + previousRP);

        if (resultText != null)
        {
            resultText.text = won ? "VICTORY!" : "DEFEAT";
            resultText.color = won ? victoryColor : defeatColor;
        }
        else Debug.LogError("Result Text reference missing!");

        if (resultSubtitle != null)
        {
            resultSubtitle.text = won
                ? "YOU WON THE MATCH"
                : "BETTER LUCK NEXT TIME";
        }
        else Debug.LogError("Subtitle reference missing!");

        if (rpChangeText != null)
        {
            float change = data.CurrentRP - previousRP;

            rpChangeText.text =
                (change >= 0 ? "+" : "") +
                change.ToString("0") + " RP";

            rpChangeText.color =
                change >= 0 ? victoryColor : defeatColor;
        }
        else Debug.LogError("RP Change reference missing!");

        if (totalRPText != null)
        {
            totalRPText.text =
                "TOTAL RP: " + data.CurrentRP.ToString("0");

            totalRPText.color = goldColor;
        }
        else Debug.LogError("Total RP reference missing!");

        if (rankText != null)
        {
            rankText.text =
                data.CurrentRank + " " + data.CurrentRankLevel;

            rankText.color = goldColor;
        }
        else Debug.LogError("Rank reference missing!");

        Debug.Log("ALL RANKED UI TEXT UPDATED!");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
