using UnityEngine;

public class DataManager : MonoBehaviour
{
    // One shared DataManager that any script can reach with DataManager.Instance
    public static DataManager Instance { get; private set; }

    public string PlayerName; // name typed on the menu

    private void Awake()
    {
        // If one already exists (e.g. coming back to the menu), get rid of the duplicate
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // survive scene loads
    }
}
