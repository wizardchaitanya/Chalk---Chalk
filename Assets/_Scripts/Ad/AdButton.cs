using TMPro;
using UnityEngine;
using UnityEngine.UI;

// "Watch ad" button on the main menu.
[RequireComponent(typeof(Button))]
public class AdButton : MonoBehaviour
{
    public TMP_Text label;      // optional

    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            AudioManager.UIClick();
            if (AdManager.Instance) AdManager.Instance.ShowForStar();
        });
    }

    void Update()
    {
        bool left = Wallet.CanEarnAdStar;
        bool ready = AdManager.Instance && AdManager.Instance.Ready;
        button.interactable = left && ready;

        if (!label) return;
        string count = " (" + Wallet.AdStarsToday + "/" + Wallet.AdStarsPerDay + ")";
        label.text = !left ? "Come back tomorrow" + count
                   : ready ? "Watch ad: +1 Star" + count
                   : "Loading ad..." + count;
    }
}
