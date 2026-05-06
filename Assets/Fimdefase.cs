using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDeFase : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Jogador")
        {
            Debug.Log("Fase concluída!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}