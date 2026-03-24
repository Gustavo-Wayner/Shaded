using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Shade_terminal_script : MonoBehaviour
{
    [SerializeField] public string myFloor = "First";
    private GameObject player; // referencia ao jogador
    private Logic_script logic; // referencia ao script do gerenciador de logica
    private SpriteRenderer overlaySprite; // sprite azul de ativação do terminal
    public float range = 7.3f; // distancia da maxima da luz para que ela alcançe o terminal

    public float dist = 0.3f; // distancia para que o jogador cubra o terminal, impedindo a chegada de luz
    public LayerMask obstacleMask = new LayerMask(); // Camada dos objetos que podem obstruir a luz de chegar ao terminal
    public bool is_lit = false; // booleano que armazena o estado do terminal (está iluminado ou não)
    void Awake()
    {
        // auto inicializaçao das variaveis referencia
        if (logic == null) logic = GameObject.FindWithTag("Logic handler").GetComponent<Logic_script>();
        if (overlaySprite == null) overlaySprite = transform.Find("overlay").GetComponent<SpriteRenderer>();
        if (player == null) player = GameObject.FindWithTag("Player");

        obstacleMask = LayerMask.GetMask(myFloor + " Floor Foreground", myFloor + " Floor Foreground S");
    }

    void Update()
    {
        switch (logic.isPaused)
        {
            case false:
                int light_count = 0; // quantas luzes atingiram o terminal

                // checando se o  jogador está cobrindo o terminal
                if (!((player.transform.position - transform.position).magnitude < dist))
                {
                    // passando por todas as esferas para checar se atingiram o terminal
                    foreach (var sphere in logic.Light_spheres)
                    {
                        if (sphere.GetComponent<ballz_script>().light2D.enabled)
                        {
                            Vector3 lightPosition = sphere.transform.position;
                            float distance = Vector3.Distance(transform.position, lightPosition);

                            // dispara uma linha da esfera ao terminal e determina se há uma obstrução entre ambos
                            bool blocked = Physics2D.Linecast(lightPosition, transform.position, obstacleMask);

                            is_lit = blocked == false && distance <= range;
                            if (is_lit) light_count++;
                        }
                    }

                    if (player.GetComponent<player_script>().sphere != null)
                    {
                        LayerMask playerCarrying = LayerMask.GetMask(myFloor + " Floor Foreground");
                        if (!Physics2D.Linecast(player.transform.position, transform.position, playerCarrying) && (player.transform.position - transform.position).magnitude <= range)
                        {
                            light_count++;
                        }
                    }
                }

                is_lit = light_count > 0;

                // ativa / desativa o sprite azul de ativação
                overlaySprite.enabled = light_count == 0;
            
                break;
        }
    }
}