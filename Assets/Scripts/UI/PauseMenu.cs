using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public void OnResumePressed()
    {
        GameManager.Instance?.ResumeGame();
    }

    public void OnRetryPressed()
    {
        gameObject.SetActive(false);
        // reloads the current scene to retry from the beginning
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnDebugPressed()
    {
        Debug.Log("Hi!");
    }
}
