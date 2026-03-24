using UnityEngine;

public class box : MonoBehaviour
{
    private InputHandler inputHandler;
    [SerializeField] public string myFloor = "First";
    public float dist = 1f;

    [Header("Drag blocking (optional)")]
    public LayerMask obstacleMask;   // set in Inspector to your Walls/Obstacles layer(s)

    private Logic_script logic;
    private bool isDragging;
    private Rigidbody2D rb;
    private GameObject player;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        isDragging = false;

        // Use the player's input handler
        inputHandler = player.GetComponent<InputHandler>();

        logic = GameObject.Find("Logic handler").GetComponent<Logic_script>();
    }

    void Update()
    {
        switch (logic.isPaused)
        {
            case false:
                if (!inputHandler.drag())
                {
                    rb.linearVelocity = Vector2.zero;
                    isDragging = false;
                    player.GetComponent<player_script>().Box = null;
                } 
                else if (isDragging)
                {
                    float d = (player.transform.position - transform.position).magnitude;
                    bool tooFar = d > dist;
                    bool blocked = IsBlocked();

                    if (tooFar || blocked)
                    {
                        rb.linearVelocity = Vector2.zero;
                        isDragging = false;
                        player.GetComponent<player_script>().Box = null;
                    }
                    else
                    {
                        // Follow player's ACTUAL current velocity (already reflects slow-down)
                        rb.linearVelocity = player.GetComponent<Rigidbody2D>().linearVelocity;
                    }
                }
                break;

            default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Start dragging when player presses drag WHILE near
            if (!isDragging && inputHandler.drag())
            {
                isDragging = true;
                player.GetComponent<player_script>().Box = this;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isDragging)
            {
                rb.linearVelocity = Vector2.zero;
                isDragging = false;
                player.GetComponent<player_script>().Box = null;
            }
        }
    }

    // Optional: break drag when an obstacle stands between player and box
    bool IsBlocked()
    {
        if (obstacleMask == 0) return false; // not configured
        Vector2 a = transform.position;
        Vector2 b = player.transform.position;

        var hit = Physics2D.Linecast(a, b, obstacleMask);
        return hit.collider != null;
    }
}
