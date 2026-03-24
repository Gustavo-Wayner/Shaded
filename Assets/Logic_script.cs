using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
using System.Threading;
using Cainos.PixelArtTopDown_Basic;

public class Logic_script : MonoBehaviour
{
    private InputHandler inputHandler;
    GameObject Player;
    public int currentLevelIndex;
    private SaveData saveData;
    public bool isPaused = false;
    [SerializeField] Camera MainCamera;
    [SerializeField] public Canvas pauseMenu;
    private KeyCode PreviousKey = KeyCode.None;
    public List<ballz_script> Light_spheres; // Lista que armazena toda as instancias da esfera de luz
    public List<GameObject> Camera_Locks;
    void Awake()
    {
        // popula a lista com o script de todas as instancias da esfera de luz
        Light_spheres = new List<ballz_script>(FindObjectsOfType<ballz_script>());
        Camera_Locks = new List<GameObject>(GameObject.FindGameObjectsWithTag("Camera Lock"));

        inputHandler = GameObject.Find("player").GetComponent<InputHandler>();
        Player = GameObject.Find("player");
        saveData = SaveManager.Load();
    }

    void Update()
    {
        if (inputHandler.pause() && PreviousKey == KeyCode.None) pauseMenu.enabled = isPaused = !isPaused;
        PreviousKey = Input.GetKey(KeyCode.Escape) ? KeyCode.Escape : KeyCode.None;

        GameObject shortestDist = Camera_Locks[0];
        for( int i = 1; i < Camera_Locks.Count; i++ )
        {
            if ((Camera_Locks[i].transform.position - Player.transform.position).magnitude < (shortestDist.transform.position - Player.transform.position).magnitude)
            {
                shortestDist = Camera_Locks[i];
            }
        }
        MainCamera.GetComponent<CameraFollow>().target = shortestDist.transform;
        MainCamera.orthographicSize = shortestDist.GetComponent<lock_script>().size;
    }

    public void OnLevelCompleted()
    {
        // Only add if this level wasn't already completed
        if (!saveData.completedLevels.Contains(currentLevelIndex))
        {
            saveData.completedLevels.Add(currentLevelIndex);
            SaveManager.Save(saveData);
            Debug.Log("Level " + currentLevelIndex + " completed and saved!");
        }
        else
        {
            Debug.Log("Level " + currentLevelIndex + " already completed.");
        }
    }

    public int GetUnlockedLevelCount()
    {
        return saveData.completedLevels.Count;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Unpause()
    {
        isPaused = false;
        pauseMenu.enabled = false;
    }
    public void Quit()
    {
        Application.Quit();
    }
}

public class SaveData
{
    public List<int> completedLevels = new List<int>();
}
public static class SaveManager
{
    private static string savePath = Application.persistentDataPath + "/save.json";

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public static SaveData Load()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            return JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            return new SaveData(); // return empty data if no save exists
        }
    }
}