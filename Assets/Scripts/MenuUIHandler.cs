using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField NameInput;
    public TextMeshProUGUI BestScoreText; // optional: shows the saved record on the menu

    private void Start()
    {
        if (BestScoreText != null && DataManager.Instance != null)
        {
            BestScoreText.text = $"Best Score : {DataManager.Instance.BestPlayerName} : {DataManager.Instance.BestScore}";
        }
    }

    // Start button
    public void StartNew()
    {
        // Store the typed name so the Main scene can use it
        string playerName = NameInput.text.Trim();
        if (playerName == "")
        {
            playerName = "Player";
        }
        DataManager.Instance.PlayerName = playerName;

        SceneManager.LoadScene(1);
    }

    // Quit button
    public void Exit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
