using UnityEngine;
using TMPro;

public class AnswerBlock : MonoBehaviour
{
    public TextMeshProUGUI valueText;
    public int value;

    public void SetValue(int v)
    {
        value = v;
        valueText.text = v.ToString();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<MathGameManager>().ResolveAnswer(value);
        }
    }
}
