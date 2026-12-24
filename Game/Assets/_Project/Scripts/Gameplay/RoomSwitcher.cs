using System;
using System.Collections.Generic;
using UnityEngine;

// Shows one room (a background with its hotspots) at a time, for a scene that visits several places,
// such as the shift-1 demo going from the lobby to the fifth-floor corridor and back.
// A dialogue moves the player by raising a game event whose text starts with a route's prefix
// ("Lên tầng 5"); the move happens when that dialogue ends, so the conversation is not cut off.
public class RoomSwitcher : MonoBehaviour
{
    [Serializable]
    public class Room
    {
        public string name;
        public GameObject root;
    }

    [Serializable]
    public class Route
    {
        public string eventPrefix;
        public string room;
    }

    [SerializeField] List<Room> rooms = new List<Room>();
    [SerializeField] List<Route> routes = new List<Route>();
    [Tooltip("Room shown first. Empty = the first in the list.")]
    [SerializeField] string startRoom;

    DialogueRunner runner;
    string pendingRoom;

    public string current { get; private set; }

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.GameEvent += OnGameEvent;
        runner.Finished += OnDialogueFinished;
        Show(string.IsNullOrEmpty(startRoom) && rooms.Count > 0 ? rooms[0].name : startRoom);
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.GameEvent -= OnGameEvent;
        runner.Finished -= OnDialogueFinished;
    }

    void OnGameEvent(string gameEvent)
    {
        foreach (Route route in routes)
            if (gameEvent.StartsWith(route.eventPrefix))
                pendingRoom = route.room;
    }

    void OnDialogueFinished()
    {
        if (pendingRoom == null)
            return;
        string room = pendingRoom;
        pendingRoom = null;
        Show(room);
    }

    public void Show(string roomName)
    {
        // Phòng đầu tiên lúc mở scene không tính là đi lại.
        if (current != null && current != roomName)
            ShiftTime.Advance(ShiftTime.RoomChange, "chuyển sang " + roomName);
        current = roomName;
        foreach (Room room in rooms)
            room.root.SetActive(room.name == roomName);
    }
}
