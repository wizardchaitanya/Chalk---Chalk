using UnityEngine;
using UnityEngine.UI;

// "Privacy options" button. Visible only where the law requires it.
public class PrivacyButton : MonoBehaviour
{
    public Button button;       // a CHILD button; keep this object itself active

    void Start()
    {
        button.onClick.AddListener(() => { if (AdManager.Instance) AdManager.Instance.ShowPrivacyOptions(); });
    }

    void Update()
    {
        bool show = AdManager.Instance && AdManager.Instance.PrivacyOptionsRequired;
        if (button.gameObject.activeSelf != show) button.gameObject.SetActive(show);
    }
}
