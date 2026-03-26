using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject enemigoPrefab;
    public float intervalo = 2f;
    public static GameManager instancia;
    public int puntos = 0;
    public TextMeshProUGUI textoPuntos;

    private void Awake()
    {
        instancia = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemigo), 0f, intervalo);
    }

    void SpawnEnemigo()
    {
        float xPos = Random.Range(-8f, 8f);
        Vector2 spawnPosition = new(xPos, 3);
        Instantiate(enemigoPrefab, spawnPosition, Quaternion.identity);
    }

    public void AgregarPuntos(int cantidad)
    {
        puntos += cantidad;
        textoPuntos.text = $"Puntos: {puntos}";
    }

    public void GameOver()
    {
        PlayerPrefs.SetInt("puntos", puntos);
        SceneManager.LoadScene("GameOver");
    }
}
