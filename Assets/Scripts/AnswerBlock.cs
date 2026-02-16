using UnityEngine;
using TMPro;

public class AnswerBlock : MonoBehaviour
{
    public TextMeshPro  valueText;
    public int value;
    public float moveSpeed = 3f; // індивідуальна швидкість блоку

    public void SetValue(int v)
    {
        value = v;
        valueText.text = v.ToString();
        Debug.Log("SetValue called: " + v);

    }

    void Update()
    {
        // рухаємо блок вліво з власною швидкістю
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // якщо блок вийшов за межі камери — знищуємо
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<MathGameManager>().ResolveAnswer(value);
            Destroy(gameObject);
        }
    }
}
