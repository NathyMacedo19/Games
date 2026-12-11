using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// In-level screens: timer and caps in the HUD, win, game over and pause.
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public Text timerText;
    public Text capsText;

    [Header("Screens")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject pausePanel;
    public Text winStats;
    public Text loseTitle;
    public Text loseReason;
    public Image[] stars;
    public Sprite starOn;
    public Sprite starOff;

    [Header("Flow")]
    public string nextScene = "Level2";      // empty on the last level
    public string menuScene = "MainMenu";
    public GameObject nextLevelButton;

    RaceState shown = RaceState.Planning;
    bool allCapsShown;
    Text popup;
    float popupTime;
    bool paused;

    void Start()
    {
        Time.timeScale = 1f;
        if (capsText != null) capsText.horizontalOverflow = HorizontalWrapMode.Overflow;
        Hide(winPanel); Hide(losePanel); Hide(pausePanel);
        if (nextLevelButton != null) nextLevelButton.SetActive(!string.IsNullOrEmpty(nextScene));
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        int secs = Mathf.CeilToInt(gm.TimeLeft);
        if (timerText != null) timerText.text = (secs / 60) + ":" + (secs % 60).ToString("00");
        if (capsText != null) capsText.text = "CAPS " + gm.Caps + "/" + gm.totalCaps + " (+1 STAR)";

        // short message when the last valve cap is picked up
        if (gm.Caps >= gm.totalCaps && !allCapsShown && capsText != null)
        {
            allCapsShown = true;
            ShowPopup("ALL CAPS!  +1 STAR");
        }
        if (popup != null)
        {
            popupTime -= Time.unscaledDeltaTime;
            var c = popup.color; c.a = Mathf.Clamp01(popupTime); popup.color = c;
            if (popupTime <= 0f) { Destroy(popup.gameObject); popup = null; }
        }

        if (gm.State != shown)
        {
            shown = gm.State;
            if (shown == RaceState.Won) ShowWin(gm);
            if (shown == RaceState.Lost) ShowLose(gm);
        }

        bool canPause = gm.State == RaceState.Planning || gm.State == RaceState.Racing;
        if (canPause && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (paused) Resume(); else Pause();
        }
    }

    void ShowWin(GameManager gm)
    {
        if (winStats != null)
            winStats.text = "TIME LEFT  " + gm.TimeLeft.ToString("0.0") + " s\nVALVE CAPS  " + gm.Caps + "/" + gm.totalCaps
                          + "\nTYRE SWAPS  " + gm.Swaps;
        for (int i = 0; i < stars.Length; i++)
            if (stars[i] != null) stars[i].sprite = i < gm.Stars ? starOn : starOff;
        Show(winPanel);
    }

    void ShowLose(GameManager gm)
    {
        string r = gm.LoseReason;
        if (loseTitle != null)
            loseTitle.text = r.StartsWith("Out of time") ? "OUT OF TIME!" : r.StartsWith("Fell") ? "CRASHED!" : "GRIP LOST!";
        if (loseReason != null)
        {
            string tip = r.StartsWith("Out of time") ? "Tip: fewer wrong-tyre stretches keep your speed up."
                       : r.StartsWith("Fell") ? "Tip: big gaps need the ramp, and the ramp needs Slick."
                       : "Tip: watch the signs and swap earlier.";
            loseReason.text = r + "\n" + tip;
        }
        Show(losePanel);
    }

    void ShowPopup(string message)
    {
        var go = new GameObject("Popup", typeof(RectTransform), typeof(Text), typeof(Outline));
        var rt = (RectTransform)go.transform;
        rt.SetParent(capsText.canvas.transform, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 220f);
        rt.sizeDelta = new Vector2(1200f, 140f);
        popup = go.GetComponent<Text>();
        popup.font = capsText.font;
        popup.fontSize = 72;
        popup.fontStyle = FontStyle.Bold;
        popup.alignment = TextAnchor.MiddleCenter;
        popup.color = new Color(0.91f, 0.76f, 0.25f);
        popup.raycastTarget = false;
        popup.text = message;
        go.GetComponent<Outline>().effectDistance = new Vector2(3f, -3f);
        popupTime = 2.5f;
    }

    public void Pause() { paused = true; Time.timeScale = 0f; Show(pausePanel); }
    public void Resume() { paused = false; Time.timeScale = 1f; Hide(pausePanel); }

    public void Retry() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void NextLevel() { Time.timeScale = 1f; if (!string.IsNullOrEmpty(nextScene)) SceneManager.LoadScene(nextScene); }
    public void Menu() { Time.timeScale = 1f; SceneManager.LoadScene(menuScene); }

    static void Show(GameObject g) { if (g != null) g.SetActive(true); }
    static void Hide(GameObject g) { if (g != null) g.SetActive(false); }
}
