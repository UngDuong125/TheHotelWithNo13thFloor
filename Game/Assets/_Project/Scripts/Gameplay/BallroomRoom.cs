using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// F13-B: phòng tiệc nhìn bằng mắt Châu, chia ba góc. Bấm mũi tên hoặc phím trái phải để bước sang góc bên cạnh.
// Màn hình tối đi trong lúc bước, góc cũ tắt và góc mới bật khi đã tối hẳn.
public class BallroomRoom : MonoBehaviour
{
    [Serializable]
    public class Corner
    {
        public string name;
        [Tooltip("Ảnh nền, lớp che phía trước và các điểm bấm của góc này.")]
        public List<GameObject> parts = new List<GameObject>();
    }

    const float StickDeadzone = 0.3f;

    [Tooltip("Từ trái sang phải.")]
    [SerializeField] List<Corner> corners = new List<Corner>();
    [SerializeField] Hiding hiding;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;

    [Header("Bước đi")]
    [SerializeField] CanvasGroup darkness;
    [Tooltip("Số giây để tối hẳn, rồi chừng đó giây nữa để sáng lại.")]
    [SerializeField] float turnTime = 0.35f;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] steps;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int current;
    [SerializeField] bool isTurning;

    GameControls controls;
    bool wasHeld;

    public int Current => current;
    public bool IsTurning => isTurning;

    // Đã sang góc mới, màn hình còn đang tối.
    public event Action Turned;

    // Cả phòng đứng yên khi đang nói chuyện, đang mở bảng hay đang rời tầng.
    public static bool IsFrozen
    {
        get
        {
            DialogueRunner runner = DialogueRunner.instance;
            bool talking = runner != null && (runner.isRunning || runner.changedThisFrame);
            return talking || Floor13Pause.IsWindowOpen || SceneFader.instance.IsLeaving;
        }
    }

    void Awake()
    {
        controls = new GameControls();
        leftButton.onClick.AddListener(() => Turn(-1));
        rightButton.onClick.AddListener(() => Turn(1));
        darkness.alpha = 0;
        ShowCorner();
    }

    void OnEnable() => controls.Player.Move.Enable();

    void OnDisable() => controls.Player.Move.Disable();

    void Update()
    {
        leftButton.gameObject.SetActive(CanTurn(-1));
        rightButton.gameObject.SetActive(CanTurn(1));

        float x = controls.Player.Move.ReadValue<Vector2>().x;
        bool held = Mathf.Abs(x) > StickDeadzone;
        if (held && !wasHeld)
            Turn(x < 0 ? -1 : 1);
        wasHeld = held;
    }

    bool CanTurn(int direction)
    {
        int next = current + direction;
        return next >= 0 && next < corners.Count && !isTurning && !hiding.IsHidden && !IsFrozen;
    }

    public void Turn(int direction)
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
        if (CanTurn(direction))
            StartCoroutine(Walk(current + direction));
    }

    IEnumerator Walk(int next)
    {
        isTurning = true;
        audioSource.PlayOneShot(steps[UnityEngine.Random.Range(0, steps.Length)]);
        yield return Fade(0, 1);
        current = next;
        ShowCorner();
        Turned?.Invoke();
        audioSource.PlayOneShot(steps[UnityEngine.Random.Range(0, steps.Length)]);
        yield return Fade(1, 0);
        isTurning = false;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0; t < turnTime; t += Time.deltaTime)
        {
            darkness.alpha = Mathf.Lerp(from, to, t / turnTime);
            yield return null;
        }
        darkness.alpha = to;
    }

    void ShowCorner()
    {
        for (int i = 0; i < corners.Count; i++)
            foreach (GameObject part in corners[i].parts)
                part.SetActive(i == current);
    }
}
