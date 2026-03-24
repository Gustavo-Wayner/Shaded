using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class end_point : MonoBehaviour
{
    private InputHandler inputHandler;
    [SerializeField] private SpriteRenderer overlay;
    [SerializeField] private int hubSceneBuildIndex = 0;
    [SerializeField] private int LevelRequirement = 0;
    public float dist = 2;
    private Logic_script logic;

    void Awake()
    {
        logic = GameObject.FindGameObjectWithTag("Logic handler").GetComponent<Logic_script>();
        inputHandler = GameObject.Find("player").GetComponent<InputHandler>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && logic.GetUnlockedLevelCount() >= LevelRequirement) overlay.enabled = true;
    }

    void Update()
    {
        switch (logic.isPaused)
        {
            case false:
                if((GameObject.Find("player").transform.position - transform.position).magnitude < dist)
                {
                    Debug.Log("Close enough");
                    if (inputHandler.next() && logic.GetUnlockedLevelCount() >= LevelRequirement)
                    {
                        if (logic != null) logic.OnLevelCompleted();

                        SceneManager.LoadScene(hubSceneBuildIndex);
                    }
                }
                break;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) overlay.enabled = false;
    }
}
