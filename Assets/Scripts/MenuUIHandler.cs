using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField NameInput;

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
