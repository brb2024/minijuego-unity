using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI textoPuntajeFinal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int puntos = PlayerPrefs.GetInt("puntos", 0);
        textoPuntajeFinal.text = $"Puntaje Final: {puntos}";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Game");
        }
    }
}
