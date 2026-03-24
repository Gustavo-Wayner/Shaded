using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;


public class ballz_script : MonoBehaviour
{
    public Light2D light2D;

    public bool pickup_pressed = false;
    public InputHandler inputHandler;
    //Componente que emite luz

    public string myFloor = "First";

    private Logic_script logic; // referencia ao script do gerenciador de logica
    private GameObject player; // referencia ao jogador
    public player_script player_logic; // referencia ao script do jogador
    public float cover_distance = 0.43f; // distancia maxima para que o jogador cubra a esfera e desative a luz
    public float offset = 1.0f; // posiçao da esfera na cabeça do jogador
    public bool let_the_pedestal_handle_it = false; // variavel que gerencia a responsabilidade do input "L" entre a esfera e o pedestal

    public bool is_picked_up = false; // estado da esfera (esta sendo segurada ou não?)
    void Awake()
    {
        // inicialização das referencias
        light2D = this.GetComponent<Light2D>();
        if (logic == null) logic = GameObject.FindWithTag("Logic handler").GetComponent<Logic_script>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player");
        player_logic = player.GetComponent<player_script>();
        inputHandler = player.GetComponent<InputHandler>();
    }

    void Update()
    {
        
        switch (logic.isPaused)
        {
            case false:
                // checa se o jogador esta cobrindo a esfera {
                if ((player.transform.position - transform.position).magnitude < cover_distance && player.transform.position.y < transform.position.y)
                {
                    light2D.enabled = false;
                }
                else if (!is_picked_up) light2D.enabled = true;
                // fim da checagem }

                // se o jogador estiver segurando a esfera
                if (is_picked_up)
                {
                    // passa a esfera para a frente do jogador na ordem de renderização
                    GetComponent<SpriteRenderer>().sortingOrder = player.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    transform.position = player.transform.position + new Vector3(0, offset, 0);

                    // se o jogador pressionar "L" para largar
                    if (inputHandler.pickup() && player_logic.sphere != null && !let_the_pedestal_handle_it)
                    {
                        // acerta a camada de renderização da esfera
                        GetComponent<SpriteRenderer>().sortingOrder = player.GetComponent<SpriteRenderer>().sortingOrder;
                        transform.position += new Vector3(0, -offset - 0.3f, 0);
                        is_picked_up = false;
                        player_logic.sphere = null;
                        player_logic.sphere_logic = null;

                        light2D.enabled = true;
                        player.GetComponent<Light2D>().enabled = false;
                        player.GetComponent<ShadowCaster2D>().enabled = true;
                    }
                }
                // senão, se o jogador apertar "P" e estiver perto o suficiente para pegar a esfera
                else if ((player.transform.position - transform.position).magnitude < 0.9f && inputHandler.pickup() && !let_the_pedestal_handle_it)
                {
                    // se o jogador não ja estiver carregando uma esfera
                    if (player_logic.sphere == null)
                    {
                        //passa para o jogador a posse da esfera
                        player_logic.sphere = gameObject;
                        player_logic.sphere_logic = this;
                        is_picked_up = true;

                        light2D.enabled = false;
                        player.GetComponent<Light2D>().enabled = true;
                        player.GetComponent<ShadowCaster2D>().enabled = false;
                    }
                }
                break;
        }
    }
}