using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenuUI : MonoBehaviour
{
    
    public void OnRetryPressed()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f; // Ensure normal timescale
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnQuitPressed()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit(); // Quit the build
        #endif
    }
}
