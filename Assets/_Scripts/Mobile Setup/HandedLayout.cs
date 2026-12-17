using UnityEngine;

// Mirrors the listed control groups to the other side of the screen when left-handed is on.
public class HandedLayout : MonoBehaviour
{
    [Header("Mirrored RectTransforms")]
    [Tooltip("These RectTransforms will be mirrored to the other side of the screen when left-handed is on. " +
        "E.g. MoveGroup (left/right buttons or joystick), JumpGroup. NOT the pause button.")]
    public RectTransform[] mirror;      // e.g. MoveGroup (left/right buttons or joystick), JumpGroup. NOT the pause button.

    struct Saved { public Vector2 min, max, pivot, pos; }
    Saved[] orig;

    void Awake()
    {
        orig = new Saved[mirror.Length];
        for (int i = 0; i < mirror.Length; i++)
        {
            var r = mirror[i];
            if (!r) continue;
            orig[i] = new Saved { min = r.anchorMin, max = r.anchorMax, pivot = r.pivot, pos = r.anchoredPosition };
        }
    }

    void OnEnable() { GameSettings.Changed += Apply; Apply(); }
    void OnDisable() { GameSettings.Changed -= Apply; }

    void Apply()
    {
        bool left = GameSettings.LeftHanded;
        for (int i = 0; i < mirror.Length; i++)
        {
            var r = mirror[i];
            if (!r) continue;
            var o = orig[i];
            if (!left)
            {
                r.anchorMin = o.min; r.anchorMax = o.max; r.pivot = o.pivot; r.anchoredPosition = o.pos;
                continue;
            }
            r.anchorMin = new Vector2(1f - o.min.x, o.min.y);
            r.anchorMax = new Vector2(1f - o.max.x, o.max.y);
            r.pivot = new Vector2(1f - o.pivot.x, o.pivot.y);
            r.anchoredPosition = new Vector2(-o.pos.x, o.pos.y);
        }
    }
}