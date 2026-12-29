using TMPro;
using UnityEngine;

// Shows balances (main menu) and, optionally, the last match reward (result panel).
public class WalletUI : MonoBehaviour
{
    public TMP_Text scribblesText;     // optional
    public TMP_Text goldStarsText;     // optional
    public TMP_Text rewardText;        // optional

    void OnEnable() { Wallet.Changed += Refresh; Refresh(); }
    void OnDisable() { Wallet.Changed -= Refresh; }

    void Refresh()
    {
        if (scribblesText) scribblesText.text = Wallet.Scribbles.ToString();
        if (goldStarsText) goldStarsText.text = Wallet.GoldStars.ToString();
        if (!rewardText) return;

        var r = Wallet.LastReward;
        if (r == null) { rewardText.text = ""; return; }

        string s = "+" + r.Total + " Scribbles";
        if (r.firstWin > 0) s += "\nFirst win of the day +" + r.firstWin;
        if (r.weekly > 0) s += "\nWeekly goal +" + r.weekly;
        if (r.capped) s += "\nDaily match limit reached";
        rewardText.text = s;
    }
}
