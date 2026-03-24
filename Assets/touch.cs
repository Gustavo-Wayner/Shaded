/* using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchControls : InputHandler
{
    private int movementFingerId = -1;
    private int dragFingerId = -1;

    public override bool pickup() => IP.sphere.pickup.triggered;
    public override bool next()   => IP.endPoint.next.triggered;
    public override bool drag()   => dragFingerId != -1; // true while a drag finger is active
    public override bool pause()  => IP.pause.pause.triggered;

    public override void playerMovement(GameObject Player)
    {
        var player = Player.GetComponent<player_script>();
        var rb = player.rb;

        // --- MOVEMENT FINGER LOGIC ---
        if (Input.touchCount == 0)
        {
            rb.linearVelocity = Vector2.zero;
            movementFingerId = -1;
            dragFingerId = -1;
            return;
        }

        foreach (var t in Input.touches)
        {
            // Acquire movement finger if none
            if (movementFingerId == -1 && t.phase == TouchPhase.Began &&
                !(EventSystem.current && EventSystem.current.IsPointerOverGameObject(t.fingerId)))
            {
                movementFingerId = t.fingerId;
            }

            // Acquire drag finger if none and not the movement finger
            if (dragFingerId == -1 && t.phase == TouchPhase.Began && t.fingerId != movementFingerId)
            {
                dragFingerId = t.fingerId;
            }

            // Release movement finger
            if (t.fingerId == movementFingerId &&
                (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled))
            {
                movementFingerId = -1;
                rb.linearVelocity = Vector2.zero;
            }

            // Release drag finger
            if (t.fingerId == dragFingerId &&
                (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled))
            {
                dragFingerId = -1;
            }
        }

        // Movement update
        if (movementFingerId != -1)
        {
            Touch moveTouch = default;
            foreach (var t in Input.touches)
                if (t.fingerId == movementFingerId) { moveTouch = t; break; }

            if (moveTouch.phase == TouchPhase.Moved || moveTouch.phase == TouchPhase.Stationary)
            {
                if (Camera.main == null) return;

                float z = Camera.main.WorldToScreenPoint(Player.transform.position).z;
                Vector3 screenPos = new(moveTouch.position.x, moveTouch.position.y, z);
                Vector3 worldTouch = Camera.main.ScreenToWorldPoint(screenPos);

                Vector2 dir = (Vector2)(worldTouch - Player.transform.position);
                if (dir.sqrMagnitude < 0.0001f) { rb.linearVelocity = Vector2.zero; return; }

                dir.Normalize();
                rb.linearVelocity = dir * player.movement_speed;

                // facing
                int xSign = dir.x > 0 ? 1 : dir.x < 0 ? -1 : 0;
                int ySign = dir.y > 0 ? 1 : dir.y < 0 ? -1 : 0;
                if (math.abs(dir.x) > math.abs(dir.y))
                    player.animator.SetInteger("Direction", xSign == 1 ? 2 : 3);
                else
                    player.animator.SetInteger("Direction", ySign == 1 ? 1 : 0);

                player.animator.SetBool("IsMoving", true);
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            player.animator.SetBool("IsMoving", false);
        }
    }
}
 */