using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class text : MonoBehaviour
{
    private GameObject player;
    private TextMeshProUGUI message;
    public string content;
    void Awake()
    {
        player = GameObject.Find("player");
        message = GetComponentInChildren<TextMeshProUGUI>();

        content = message.text;
        message.text = string.Empty;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            message.text = content;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            message.text = string.Empty;
        }
    }
}
