using System.Collections.Generic;
using UnityEngine;

// Một chiếc tủ trốn được ở F13-B. Tủ cháy xém là bẫy: chui vào thì bị bắt.
public class HidingPlace : MonoBehaviour
{
    [Tooltip("Số thứ tự góc phòng có chiếc tủ này, tính từ 0.")]
    [SerializeField] int corner;
    [Tooltip("Lớp than hồng phủ lên tủ khi nó cháy xém, mỗi góc nhìn thấy tủ này có một lớp.")]
    [SerializeField] List<GameObject> scorches = new List<GameObject>();

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isScorched;

    public int Corner => corner;
    public bool IsScorched => isScorched;

    void Awake() => SetScorched(false);

    public void SetScorched(bool scorched)
    {
        isScorched = scorched;
        foreach (GameObject scorch in scorches)
            scorch.SetActive(scorched);
    }
}
