using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;

public class player_script : MonoBehaviour
{
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] public float movement_speed = 3f; // velocidade de movimento
    [SerializeField] private SpriteRenderer spriteRenderer; // referencia ao componente SpriteRenderer de player
    [SerializeField] public UnityEngine.Rigidbody2D rb; // referencia ao componente RigidBody2D de player

    [SerializeField] public string myFloor = "First";
    [HideInInspector]public Animator animator;
    public ShadowCaster2D shadow; // Sombra do jogador
    public Light2D light2D; // luz do jogador. assume ao segurar uma esfera de luz e desativa a luz da esfera
    public GameObject sphere; // Variavel em que o jogador armazena a efera quando a pega
    public ballz_script sphere_logic; // Variavel em que o jogador armazena o script da efera quando a pega
    public box Box;
    public Logic_script logic;
    void Awake()
    {
        animator = GetComponent<Animator>();

        logic = GameObject.FindWithTag("Logic handler").GetComponent<Logic_script>();
        inputHandler = GetComponent<InputHandler>();
    }
    void Update()
    {
        switch (logic.isPaused)
        {
            case false:
                movement_speed = Box == null ? 3 : 1;
                inputHandler.playerMovement(gameObject);

                if (sphere != null)
                {
                    gameObject.layer = LayerMask.NameToLayer($"{myFloor} Floor Foreground S");
                }
                else
                {
                    gameObject.layer = LayerMask.NameToLayer($"{myFloor} Floor Foreground");
                }

                if (Input.GetKey(KeyCode.H)) gameObject.layer = LayerMask.NameToLayer("Second Floor Foreground");

                break;

            default: rb.linearVelocity = Vector3.zero; break;
        }
    }
}