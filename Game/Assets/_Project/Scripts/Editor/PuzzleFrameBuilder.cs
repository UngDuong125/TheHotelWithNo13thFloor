using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Gắn PuzzleFrame (gợi ý 3 cấp, nút Bỏ qua tạm) vào bảng câu đố, dùng chung cho các script dựng prefab câu đố.
// Phải gắn trên Panel chứ không trên canvas: ShiftManager coi có PuzzleFrame đang bật là người chơi đang giải đố.
public static class PuzzleFrameBuilder
{
    const string HintsPath = "Assets/_Project/Data/Puzzles/puzzle_hints.json";
    const string CloseIconPath = "Assets/_Project/Art/UI/ui_icon_close.png";

    public static PuzzleFrame Add(GameObject panel, string puzzleId, Button hintButton, TMP_Text hintLabel,
        TMP_Text hintText, Button skipButton, UnityAction giveReward)
    {
        var frame = panel.AddComponent<PuzzleFrame>();
        var so = new SerializedObject(frame);
        so.FindProperty("puzzleId").stringValue = puzzleId;
        so.FindProperty("hintsFile").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(HintsPath);
        so.FindProperty("hintButton").objectReferenceValue = hintButton;
        so.FindProperty("hintButtonLabel").objectReferenceValue = hintLabel;
        so.FindProperty("hintText").objectReferenceValue = hintText;
        so.FindProperty("skipButton").objectReferenceValue = skipButton;
        so.ApplyModifiedPropertiesWithoutUndo();

        // onSkipped là trường private, nên lấy qua reflection để nối như kéo thả trong Inspector.
        var field = typeof(PuzzleFrame).GetField("onSkipped", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        UnityEventTools.AddPersistentListener((UnityEvent)field.GetValue(frame), giveReward);
        return frame;
    }

    // Dấu X đóng bảng ở góc trên phải, trong khung. Vùng bấm rộng hơn hình để chạm bằng ngón tay vẫn trúng.
    public static Button AddCloseButton(Transform board, Vector2 topLeft)
    {
        var go = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(board, false);
        var area = (RectTransform)go.transform;
        area.anchorMin = area.anchorMax = area.pivot = new Vector2(0, 1);
        area.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
        area.sizeDelta = new Vector2(84, 84);
        go.GetComponent<Image>().color = Color.clear;

        var icon = new GameObject("Icon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        icon.transform.SetParent(go.transform, false);
        icon.rectTransform.sizeDelta = new Vector2(60, 60);
        icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CloseIconPath);
        icon.color = new Color32(230, 194, 128, 255);
        icon.raycastTarget = false;
        var button = go.GetComponent<Button>();
        button.targetGraphic = icon;
        return button;
    }
}
