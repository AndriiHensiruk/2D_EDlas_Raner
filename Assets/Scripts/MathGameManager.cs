using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MathGameManager : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public AnswerSpawner spawner;
    public int score = 0;
    public TextMeshProUGUI scoreText;

    private Question current;

    void Start()
    {
        NextQuestion();
    }

    void NextQuestion()
    {
        current = QuestionGenerator.Generate();
        questionText.text = $"{current.a} {current.op} {current.b} = ?";
        spawner.SpawnAnswers(current);
    }

    public void ResolveAnswer(int chosen)
    {
        if (chosen == current.Result)
        {
            score += 10;
        }
        else
        {
            score -= 5;
        }
        scoreText.text = $"Score: {score}";
        NextQuestion();
    }
}
