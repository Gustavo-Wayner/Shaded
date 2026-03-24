using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Gate : MonoBehaviour
{
    [SerializeField] private List<Shade_terminal_script> shade_terminals;
    private int size_lt;
    private int size_st;
    [SerializeField] private List<Light_terminal_script> light_terminals;
    [SerializeField] private Sprite sprite_closed;
    [SerializeField] private Sprite sprite_opened;

    private Logic_script logic;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D collider2d;
    private ShadowCaster2D shadowCaster;
    private ShadowCaster2D upperShadowCaster;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider2d = GetComponent<BoxCollider2D>();
        shadowCaster = GetComponent<ShadowCaster2D>();
        upperShadowCaster = transform.Find("sh").GetComponent<ShadowCaster2D>();
        logic = GameObject.FindWithTag("Logic handler").GetComponent<Logic_script>();

        size_lt = light_terminals[0] == null ? 0 : light_terminals.Count;
        size_st = shade_terminals[0] == null ? 0 : shade_terminals.Count;
    }

    void Update()
    {
        switch (logic.isPaused)
        {
            case false:

                int light_count = 0;
                int shade_count = 0;
                if (light_terminals[0] != null)
                {
                    foreach (Light_terminal_script terminal in light_terminals)
                    {
                        if (terminal.is_lit) light_count++;
                    }
                }

                if (shade_terminals[0] != null)
                {
                    foreach (Shade_terminal_script terminal in shade_terminals)
                    {
                        if (!terminal.is_lit) shade_count++;
                    }
                }

                upperShadowCaster.enabled = shadowCaster.enabled = collider2d.enabled = !((light_count == size_lt) && (shade_count == size_st));
                spriteRenderer.sprite = collider2d.enabled ? sprite_closed : sprite_opened;
                break;
        }
    }
}
