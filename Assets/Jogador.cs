using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jogador : MonoBehaviour
{
    private Rigidbody2D rb;
    public float velocidade = 5f;
    public float forcaPulo = 7f;
    private bool noChao = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float movimento = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(movimento * velocidade, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && noChao)
        {
            rb.velocity = new Vector2(rb.velocity.x, forcaPulo);
            noChao = false;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        noChao = true;
    }

    void OnCollisionExit2D(Collision2D other)
    {
        noChao = false;
    }
}