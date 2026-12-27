using UnityEngine;
using UnityEngine.SceneManagement;

// Boot is the first scene in the build; it only hands over to the main menu.
public class LoadSceneOnStart : MonoBehaviour
{
    [SerializeField] string sceneName = "MainMenu";

    void Start()
    {
        SceneManager.LoadScene(sceneName);
    }
}
