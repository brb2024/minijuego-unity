using UnityEngine;

public class Jugador : MonoBehaviour
{
    public float velocidad = 5f;
    public float limiteX = 8f;
    public float limiteY = 4f;
    public GameObject balaPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        transform.Translate(Time.deltaTime * velocidad * new Vector2(moveX, moveY));

        Vector2 posicion = transform.position;
        posicion.x = Mathf.Clamp(posicion.x, -limiteX, limiteX);
        posicion.y = Mathf.Clamp(posicion.y, -limiteY, limiteY);
        transform.position = posicion;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(balaPrefab, transform.position, Quaternion.identity);
        }

        // Debug.Log("Posición del jugador: " + transform.position);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemigo"))
        {
            GameManager.instancia.GameOver();
        }
    }
}
