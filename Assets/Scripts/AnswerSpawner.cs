using UnityEngine;

public class AnswerSpawner : MonoBehaviour
{
    public AnswerBlock blockPrefab;
    public Transform correctSpawnPoint;   // позиція для правильного блоку
    public Transform wrongSpawnPoint;     // позиція для неправильного блоку

    public void SpawnAnswers(Question q)
    {
        // Спочатку очищаємо старі блоки
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Правильний блок
        var correctBlock = Instantiate(blockPrefab, correctSpawnPoint.position, Quaternion.identity, transform);
        correctBlock.SetValue(q.Result);
        correctBlock.moveSpeed = Random.Range(2f, 5f);

        // Неправильний блок
        int wrongAnswer = QuestionGenerator.GetWrongAnswer(q);
        var wrongBlock = Instantiate(blockPrefab, wrongSpawnPoint.position, Quaternion.identity, transform);
        wrongBlock.SetValue(wrongAnswer);
        wrongBlock.moveSpeed = Random.Range(2f, 5f);
    }
}
