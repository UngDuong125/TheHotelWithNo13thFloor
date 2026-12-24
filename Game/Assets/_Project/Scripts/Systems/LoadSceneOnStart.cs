using UnityEngine;
using UnityEngine.SceneManagement;

// Boot is the first scene in the build; for now it only hands over to the first playable scene.
public class LoadSceneOnStart : MonoBehaviour
{
    [SerializeField] string sceneName = "L02";

    void Start()
    {
        SceneManager.LoadScene(sceneName);
    }
}
