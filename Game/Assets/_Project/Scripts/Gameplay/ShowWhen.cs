using System.Collections.Generic;
using UnityEngine;

// Bật tắt vật trong phòng theo biến: vũng nước dưới cửa 505 tới khi khóa vòi, Bóng Cháy biến mất khi giải xong P10.
// Đặt script ở object luôn bật, không đặt trên chính vật bị tắt.
public class ShowWhen : MonoBehaviour
{
    [SerializeField] List<DialogueCondition> conditions = new List<DialogueCondition>();
    [Tooltip("Bật khi mọi điều kiện đúng.")]
    [SerializeField] List<GameObject> show = new List<GameObject>();
    [Tooltip("Tắt khi mọi điều kiện đúng.")]
    [SerializeField] List<GameObject> hide = new List<GameObject>();

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isTrue;

    void OnEnable()
    {
        DialogueVariables.Changed += OnVariableChanged;
        Refresh();
    }

    void OnDisable() => DialogueVariables.Changed -= OnVariableChanged;

    void OnVariableChanged(string variable, int from, int to) => Refresh();

    void Refresh()
    {
        isTrue = DialogueVariables.AllTrue(conditions);
        foreach (GameObject target in show)
            target.SetActive(isTrue);
        foreach (GameObject target in hide)
            target.SetActive(!isTrue);
    }
}
