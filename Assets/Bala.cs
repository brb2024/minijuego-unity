using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 10f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Time.deltaTime * velocidad * Vector2.up);

        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }
}
