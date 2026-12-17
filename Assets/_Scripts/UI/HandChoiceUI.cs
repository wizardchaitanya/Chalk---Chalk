using System;
using UnityEngine;
using UnityEngine.UI;

public class HandChoiceUI : MonoBehaviour
{
    public GameObject panel;            // "Choose your hand" panel with two buttons
    public Button rightButton, leftButton; // rightbutton = right hand, leftbutton = left hand

    Action done;

    public static bool NeedsAsk => (Application.isMobilePlatform || Application.isEditor) && !GameSettings.HandChosen;

    void Awake()
    {
        if (panel) panel.SetActive(false);
        if (rightButton) rightButton.onClick.AddListener(() => Pick(false));
        if (leftButton) leftButton.onClick.AddListener(() => Pick(true));
    }

    public void Open(Action onDone) { done = onDone; panel.SetActive(true); }

    void Pick(bool left)
    {
        AudioManager.UIClick();
        GameSettings.LeftHanded = left;
        GameSettings.Save();
        panel.SetActive(false);
        done?.Invoke();
    }
}