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
}
