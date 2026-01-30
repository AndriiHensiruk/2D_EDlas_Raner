using UnityEngine;

public class LoopingBackground  : MonoBehaviour
{
    public float scrollSpeed = 2f;      // швидкість руху
    public float resetPositionX = -7f; // межа зліва (де фон зникає)
    public float startPositionX = 7f;  // позиція справа (де фон знову з’являється)

    void Update()
    {
        // Рухаємо фон вліво
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // Якщо фон вийшов за межу зліва — переносимо його вправо
        if (transform.position.x <= resetPositionX)
        {
            transform.position = new Vector3(startPositionX, transform.position.y, transform.position.z);
        }
    }
}
