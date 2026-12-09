using UnityEngine;
using TMPro;

[ExecuteAlways]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-1000)]
public class S4ChineseFont : MonoBehaviour
{
    private static TMP_FontAsset chineseFont;
    private static Font sourceFont;
    private const string Required = "未收藏";
    private void OnEnable() => Apply();
    private void Start() => Apply();

    private void Apply()
    {
        if (!chineseFont)
        {
            foreach (string name in new[] { "Microsoft JhengHei", "Microsoft JhengHei UI", "Noto Sans CJK TC", "Noto Sans TC", "Noto Sans CJK SC", "PingFang TC", "Droid Sans Fallback", "Arial Unicode MS" })
            {
                var candidate = Font.CreateDynamicFontFromOSFont(name, 32);
                if (!candidate) continue;
                bool valid = true;
                foreach (char ch in Required) if (!candidate.HasCharacter(ch)) valid = false;
                if (!valid) continue;
                sourceFont = candidate;
                chineseFont = TMP_FontAsset.CreateFontAsset(sourceFont);
                if (chineseFont) { chineseFont.hideFlags = HideFlags.HideAndDontSave; break; }
            }
        }
        if (!chineseFont) return;
        foreach (var label in GetComponentsInChildren<TMP_Text>(true))
        {
            if (label.gameObject.name != "Uncollected") continue;
            if (label.font != chineseFont) label.font = chineseFont;
            if (label.text != Required) label.text = Required;
        }
    }
}
