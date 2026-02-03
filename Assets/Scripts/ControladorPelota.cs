using System.Collections;
using UnityEngine;

public class ControladorPelota : MonoBehaviour
{

    private Rigidbody2D rb;
    [SerializeField] float force;
    [SerializeField] float delay;
    [SerializeField] GameManager gameManager;
    [SerializeField] AudioClip pongSound;
    [SerializeField] AudioClip pongSound2;


    const float MIN_ANG = 25.0f;
    const float MAX_ANG = 40.0f;
    AudioSource sfx;  // Componente AudioSource

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfx = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        //throwBall();
        //Invoke("throwBall", delay);
        transform.position = new Vector3(0, 0, 0); //Vector3.zero;

        int directionX = Random.Range(0, 2) == 0 ? -1 : 1; // El límite superior es exclusivo (el 2 quedaría fuera).
        StartCoroutine(throwBall(directionX));
    }

    IEnumerator throwBall(int directionX)
    {

        transform.position = new Vector3(0, 0, 0); //Vector3.zero;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(delay);

        float angulo = Random.Range(MIN_ANG, MAX_ANG) * Mathf.Deg2Rad;
        int directionY = Random.Range(0, 2) == 0 ? -1 : 1;

        float x = Mathf.Cos(angulo) * directionX;
        float y = Mathf.Sin(angulo) * directionY;

        rb.AddForce(new Vector2(x, y) * force, ForceMode2D.Impulse);

    }

    // Update is called once per frame
    



    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Gol en " + other.tag + "!!");
        sfx.clip = pongSound2;
        sfx.Play();

        if (other.tag.Equals("Porteria Roja"))
        {
            // Lanzaremos la pelota hacia la derecha
            gameManager.AddPointP1();
            StartCoroutine(throwBall(1));
        }
        else if (other.tag.Equals("Portería Azul"))
        {
            // Lanzaremos la pelota hacia la izquierda
            gameManager.AddPointP2();
            StartCoroutine(throwBall(-1));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión!");
        sfx.clip = pongSound;
        sfx.Play();
    }
    
}
