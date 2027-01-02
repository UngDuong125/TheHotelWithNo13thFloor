using UnityEngine;

// Lối ra tầng 13: về cabin thang máy. Giờ lúc ra đã chốt khi vào, nên ở lại lâu hay mau cũng ra đúng giờ đó.
public class Floor13Exit : MonoBehaviour
{
    [SerializeField] string scene = "Elevator";

    public void Leave() => RoomTravel.Go(scene, Floor13.Number, Floor13.MinutesToExit);
}
