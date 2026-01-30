using UnityEngine;
using System.Collections.Generic;

public class AnswerSpawner : MonoBehaviour
{
    public AnswerBlock blockPrefab;
    public Transform[] spawnPoints; // позиції для блоків

    public void SpawnAnswers(Question q)
    {
        // очистити старі блоки
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        var answers = QuestionGenerator.GetAnswers(q, spawnPoints.Length);
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            var block = Instantiate(blockPrefab, spawnPoints[i].position, Quaternion.identity, transform);
            block.SetValue(answers[i]);
        }
    }
}
