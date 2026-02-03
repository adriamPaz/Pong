using UnityEngine;
using TMPro;
 //Pqra que recoñeza "TMP Text"

public class GameManager : MonoBehaviour
{
    int p1Score;
    int p2Score;
    bool running = false;
    bool gameOver = false;
    [SerializeField] TMP_Text txtP1Score;
    [SerializeField] TMP_Text txtP2Score;
    [SerializeField] TMP_Text txtWinner;
    [SerializeField] TMP_Text txtStart;
    [SerializeField] GameObject pelota;
    

    AudioSource sfx;

    void Update()
    {
        if (!running && !gameOver && Input.GetKeyDown(KeyCode.Space))
        {
            // Activamos la pelota 
            pelota.SetActive(true);
            // Indicamos que el juego ha comenzado
            running = true;
            // Ocultamos el texto de inicio
            if (txtStart != null)
            {
                txtStart.gameObject.SetActive(false);
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }


    public void AddPointP1()
    {
        if (gameOver) return;
        
        p1Score++;
        txtP1Score.text = p1Score.ToString();
        CheckWinner();
    }
    public void AddPointP2()
    {
        if (gameOver) return;
        
        p2Score++;
        txtP2Score.text = p2Score.ToString();
        CheckWinner();
    }

    void CheckWinner()
    {
        if (p1Score >= 10)
        {
            EndGame("Blue");
        }
        else if (p2Score >= 10)
        {
            EndGame("Red");
        }
    }

    void EndGame(string playerColor)
    {
        gameOver = true;
        running = false;
        pelota.SetActive(false);
        
        if (txtWinner != null)
        {
            txtWinner.text = "The winner is player: " + playerColor;
            txtWinner.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("txtWinner is not assigned in the Inspector!");
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;

        if (tag.Equals("Pala"))
            Debug.Log("Colisión con Pala 1!");
        else if (tag.Equals("Pala (1)"))
            Debug.Log("Colisión con Pala 2!");
    
      
    }
    void Start()
    {
        Cursor.visible = false;
        if (txtWinner != null)
        {
            txtWinner.gameObject.SetActive(false);
        }
    }
}