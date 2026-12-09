using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    // One shared DataManager that any script can reach with DataManager.Instance
    public static DataManager Instance { get; private set; }

    public string PlayerName;     // name typed on the menu
    public string BestPlayerName; // who holds the best score
    public int BestScore;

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

        LoadBestScore(); // pull in the record from last session, if there is one
    }

    // JsonUtility needs a [Serializable] class to save
    [System.Serializable]
    class SaveData
    {
        public string BestPlayerName;
        public int BestScore;
    }

    public void SaveBestScore()
    {
        SaveData data = new SaveData();
        data.BestPlayerName = BestPlayerName;
        data.BestScore = BestScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadBestScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            BestPlayerName = data.BestPlayerName;
            BestScore = data.BestScore;
        }
    }
}
