using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Hành lang dùng chung cho các tầng không có scene riêng. Đọc tầng từ biến floor lúc vào scene,
// ghi số tầng lên biển treo và bật đúng nhóm cửa của tầng đó.
public class SharedCorridor : MonoBehaviour
{
    [Serializable]
    public class FloorDoors
    {
        public int floor;
        public GameObject doors;
    }

    [Serializable]
    public class DoorPlate
    {
        public TMP_Text text;
        [Tooltip("Số thứ tự phòng: 1 ở tầng 4 thành 401.")]
        public int room;
    }

    [SerializeField] TMP_Text floorSign;
    [Tooltip("Tầng có cửa riêng, ví dụ tầng 3 có kho đồ.")]
    [SerializeField] List<FloorDoors> specialFloors = new List<FloorDoors>();
    [Tooltip("Nhóm cửa cho các tầng còn lại.")]
    [SerializeField] GameObject guestDoors;
    [SerializeField] List<DoorPlate> guestPlates = new List<DoorPlate>();
    [Tooltip("Tầng dùng khi bấm Play thẳng scene này.")]
    [SerializeField] int testFloor = 4;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int floor;

    void Awake()
    {
        floor = RoomTravel.Floor;
        if (floor == 0)
        {
            floor = testFloor;
            DialogueVariables.Set(RoomTravel.FloorVariable, floor);
        }

        floorSign.text = "TẦNG " + floor;
        bool special = false;
        foreach (FloorDoors entry in specialFloors)
        {
            entry.doors.SetActive(entry.floor == floor);
            special |= entry.floor == floor;
        }
        guestDoors.SetActive(!special);
        foreach (DoorPlate plate in guestPlates)
            plate.text.text = (floor * 100 + plate.room).ToString();
    }
}
