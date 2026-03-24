using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class laser_pedestal : MonoBehaviour
{
    private GameObject player; // referencia ao jogador
    private player_script player_logic; // script do jogador
    public float dist = 1.2f; // distancia para interagir com o jogador
    public GameObject sphere; // referencia a esfera armazenada
    public ballz_script sphere_logic; // script da esfera referida
    public SpriteRenderer sphere_renderer; // referencia ao membro SpriteRenderer da esfera
    public float angleDeg = 0f;
    void Awake()
    {
        // Inicialização das variaveis referentes ao jogador
        if (player == null) player = GameObject.FindWithTag("Player");
        player_logic = player.GetComponent<player_script>();
    }

    void Update()
    {
        // evento em que o jogador esta proximo o suficiente para interagir com o pedestal
        if ((player.transform.position - transform.position).magnitude < dist)
        {
            // passagem do input de "L" para o peddestal. necessario para evitar a disputa deste input entre o pedestal e o script daa esfera
            if (sphere != null) sphere_logic.let_the_pedestal_handle_it = true;
            else if (player_logic.sphere != null) player_logic.sphere_logic.let_the_pedestal_handle_it = true;

            // evento em que o jogador possuir uma esfera e pressionar "L" -> passa a posse da esfera ao pedestal
            if (player_logic.sphere != null && Input.GetKeyDown(KeyCode.L) && sphere == null) // a ultima condição serve para evitar que o jogador entregue uma esfera a um terminal que ja possui uma
            {
                sphere = player_logic.sphere; // tranfere o GameObject sphere do jogador ao pedestal
                sphere_logic = player_logic.sphere_logic; // tranfere o script de sphere do jogador ao pedestal
                sphere_logic.is_picked_up = false; // atualização de estado
                sphere_logic.light2D.enabled = true; // assegura que a luz da esfera esteja ativada
                sphere.GetComponent<SpriteRenderer>().enabled = false; // esconde o sprite da esfera

                // remove a posse dessas variaveis do player
                player.GetComponent<Light2D>().enabled = false; // desativa o componente Light2D do jogador
                player_logic.sphere = null;
                player_logic.sphere_logic = null;
                sphere.transform.position = transform.position;
            }

            // evento em que o pedestal possuir uma esfera e o jogador pressionar "P" -> passa a posse da esfera ao jogador
            else if (sphere != null && Input.GetKeyDown(KeyCode.P) && player_logic.sphere == null) // a ultima condição serve para evitar que o jogador pegue uma egunda esfera de um terminal se ja possui uma
            {
                player_logic.sphere = sphere; // tranfere o GameObject sphere do pedestal ao jogador
                player_logic.sphere_logic = sphere_logic; // tranfere o script de sphere do pedestal ao jogador
                player.GetComponent<Light2D>().enabled = true; // ativa o componente Light2D do jogador
                player_logic.sphere.GetComponent<SpriteRenderer>().enabled = true; // mostra o sprite da esfera

                // remove a posse dessas variaveis do pedestal
                sphere_logic.light2D.enabled = false;
                sphere = null;
                sphere_logic = null;

                player_logic.sphere.transform.position = player.transform.position + new Vector3(0, player_logic.sphere.GetComponent<ballz_script>().offset, 0);
                player_logic.sphere_logic.is_picked_up = true; // atualização de estado
            }
        }
        // devoluçao da checagem do input "L" caso o jogador esteja longe de um pedestal
        else if (sphere != null) sphere_logic.let_the_pedestal_handle_it = false;
        else if (player_logic.sphere != null) player_logic.sphere_logic.let_the_pedestal_handle_it = false;
    }
}
