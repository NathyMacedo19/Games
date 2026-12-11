using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu: Play, How to play, Quit.
public class MainMenu : MonoBehaviour
{
    public string firstLevel = "Level1";
    public GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 1f;
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void Play() { SceneManager.LoadScene(firstLevel); }
    public void ShowHowToPlay() { if (howToPlayPanel != null) howToPlayPanel.SetActive(true); }
    public void HideHowToPlay() { if (howToPlayPanel != null) howToPlayPanel.SetActive(false); }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
