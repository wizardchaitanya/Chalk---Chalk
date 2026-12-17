
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankedProfileUI : MonoBehaviour
{
    [Header("Section Headings")]
    [SerializeField] private TMP_Text profileHeading;
    [SerializeField] private TMP_Text progressHeading;
    [SerializeField] private TMP_Text statsHeading;

    [Header("Ranked Profile")]
    [SerializeField] private TMP_Text currentRPText;
    [SerializeField] private TMP_Text currentRankText;

    [Header("Rank Progress")]
    [SerializeField] private Slider rankProgressSlider;
    [SerializeField] private TMP_Text rankProgressText;

    [Header("Match Record")]
    [SerializeField] private TMP_Text winsText;
    [SerializeField] private TMP_Text lossesText;
    [SerializeField] private TMP_Text drawsText;
    [SerializeField] private TMP_Text matchesText;

    [Header("Optional Background Images")]
    [SerializeField] private Image profileBackground;
    [SerializeField] private Image progressBackground;
    [SerializeField] private Image statsBackground;

    private ProgressionManager progressionManager;

    private readonly Color headingColor =
        new Color(0.35f, 0.85f, 1f);

    private readonly Color goldColor =
        new Color(1f, 0.78f, 0.25f);

    private readonly Color winColor =
        new Color(0.25f, 0.9f, 0.5f);

    private readonly Color lossColor =
        new Color(1f, 0.32f, 0.32f);

    private readonly Color drawColor =
        new Color(1f, 0.75f, 0.25f);

    private readonly Color normalColor =
        new Color(0.85f, 0.88f, 0.95f);

    private void Start()
    {
        progressionManager = FindObjectOfType<ProgressionManager>();

        SetupUI();
        RefreshProfile();
    }

    private void SetupUI()
    {
        SetHeading(profileHeading, "RANKED PROFILE");
        SetHeading(progressHeading, "RANK PROGRESS");
        SetHeading(statsHeading, "MATCH RECORD");

        if (profileBackground != null)
            profileBackground.color = new Color(0.09f, 0.11f, 0.16f);

        if (progressBackground != null)
            progressBackground.color = new Color(0.11f, 0.14f, 0.20f);

        if (statsBackground != null)
            statsBackground.color = new Color(0.09f, 0.11f, 0.16f);

        SetTextColor(currentRPText, goldColor);
        SetTextColor(winsText, winColor);
        SetTextColor(lossesText, lossColor);
        SetTextColor(drawsText, drawColor);
        SetTextColor(matchesText, normalColor);

        if (rankProgressSlider != null)
        {
            rankProgressSlider.minValue = 0f;
            rankProgressSlider.maxValue = 1f;
        }
    }

    private void SetHeading(TMP_Text text, string value)
    {
        if (text == null) return;

        text.text = value;
        text.color = headingColor;
        text.fontStyle = FontStyles.Bold;
    }

    private void SetTextColor(TMP_Text text, Color color)
    {
        if (text != null)
            text.color = color;
    }

    public void RefreshProfile()
    {
        if (progressionManager == null)
            progressionManager = FindObjectOfType<ProgressionManager>();

        if (progressionManager == null) return;

        PlayerProgressionData data =
            progressionManager.GetLocalPlayerData();

        if (data == null) return;

        if (currentRPText != null)
            currentRPText.text = data.CurrentRP.ToString("0") + " RP";

        if (currentRankText != null)
        {
            currentRankText.text =
                data.CurrentRank + " " + data.CurrentRankLevel;

            currentRankText.color = GetRankColor(data.CurrentRank);
        }

        if (winsText != null)
            winsText.text = "WINS     " + data.Wins;

        if (lossesText != null)
            lossesText.text = "LOSSES   " + data.Losses;

        if (drawsText != null)
            drawsText.text = "DRAWS    " + data.Draws;

        if (matchesText != null)
            matchesText.text =
                "TOTAL MATCHES     " + data.RankedMatchesPlayed;

        UpdateRankProgress(data.CurrentRP, data.CurrentRank);
    }

    private Color GetRankColor(PlayerRank rank)
    {
        switch (rank)
        {
            case PlayerRank.ChalkDust:
                return Color.gray;

            case PlayerRank.Scribbler:
                return new Color(0.45f, 0.8f, 0.65f);

            case PlayerRank.Sketcher:
                return new Color(0.3f, 0.75f, 1f);

            case PlayerRank.Draftsman:
                return new Color(0.65f, 0.55f, 1f);

            case PlayerRank.Illustrator:
                return new Color(1f, 0.55f, 0.8f);

            case PlayerRank.ChalkMaster:
                return new Color(1f, 0.65f, 0.25f);

            case PlayerRank.Legend:
                return goldColor;

            default:
                return Color.white;
        }
    }

    private void UpdateRankProgress(float rp, PlayerRank rank)
    {
        float lowerLimit = 0f;
        float upperLimit = 800f;

        switch (rank)
        {
            case PlayerRank.ChalkDust:
                lowerLimit = 0f;
                upperLimit = 800f;
                break;

            case PlayerRank.Scribbler:
                lowerLimit = 800f;
                upperLimit = 1000f;
                break;

            case PlayerRank.Sketcher:
                lowerLimit = 1000f;
                upperLimit = 1200f;
                break;

            case PlayerRank.Draftsman:
                lowerLimit = 1200f;
                upperLimit = 1400f;
                break;

            case PlayerRank.Illustrator:
                lowerLimit = 1400f;
                upperLimit = 1600f;
                break;

            case PlayerRank.ChalkMaster:
                lowerLimit = 1600f;
                upperLimit = 1800f;
                break;

            case PlayerRank.Legend:
                lowerLimit = 1800f;
                upperLimit = 1800f;
                break;
        }

        float progress = upperLimit > lowerLimit
            ? Mathf.Clamp01((rp - lowerLimit) /
                            (upperLimit - lowerLimit))
            : 1f;

        Color rankColor = GetRankColor(rank);

        if (rankProgressSlider != null)
        {
            rankProgressSlider.value = progress;

            if (rankProgressSlider.fillRect != null)
            {
                Image fillImage =
                    rankProgressSlider.fillRect.GetComponent<Image>();

                if (fillImage != null)
                    fillImage.color = rankColor;
            }
        }

        if (rankProgressText != null)
        {
            rankProgressText.color = rankColor;

            rankProgressText.text = rank == PlayerRank.Legend
                ? "MAXIMUM RANK REACHED"
                : Mathf.Max(0f, upperLimit - rp).ToString("0")
                  + " RP TO NEXT RANK";
        }
    }
}
