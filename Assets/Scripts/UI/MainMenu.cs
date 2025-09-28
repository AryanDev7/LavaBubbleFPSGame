using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void OnPlayPressed()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.StartGame();
    }

    public void OnQuitPressed()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
