// Keyboard.cs
using UnityEngine;

public class Keyboard : InputHandler
{
    public override bool pickup() { return Input.GetKeyDown(KeyCode.P); }
    public override bool next()   { return Input.GetKey(KeyCode.N); }
    public override bool drag() { return Input.GetKey(KeyCode.O); }
    public override bool pause() { return Input.GetKey(KeyCode.Escape); }

    public override void playerMovement(GameObject Player)
    {
        var player = Player.GetComponent<player_script>();
        var rb = Player.GetComponent<Rigidbody2D>();

        Vector2 dir = Vector2.zero;

        if (Input.GetKey(KeyCode.A)) { dir.x = -1; player.animator.SetInteger("Direction", 3); }
        else if (Input.GetKey(KeyCode.D)) { dir.x = 1; player.animator.SetInteger("Direction", 2); }

        if (Input.GetKey(KeyCode.W)) { dir.y = 1; player.animator.SetInteger("Direction", 1); }
        else if (Input.GetKey(KeyCode.S)) { dir.y = -1; player.animator.SetInteger("Direction", 0); }

        dir.Normalize();
        player.animator.SetBool("IsMoving", dir.sqrMagnitude > 0f);

        rb.linearVelocity = player.movement_speed * dir;
    }
}
