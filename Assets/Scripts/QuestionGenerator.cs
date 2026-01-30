using System; 
using System.Collections.Generic;
public struct Question
{
    public int a, b;
    public char op; // '+', '-', '*'
    public int Result => op == '+' ? a + b : op == '-' ? a - b : a * b;
}

public static class QuestionGenerator
{
    static System.Random rng = new System.Random();

    public static Question Generate()
    {
        char[] ops = new[] { '+', '-', '*' };
        char op = ops[rng.Next(ops.Length)];
        int a = rng.Next(1, 10);
        int b = rng.Next(1, 10);

        if (op == '-' && b > a) (a, b) = (b, a);

        return new Question { a = a, b = b, op = op };
    }

    public static List<int> GetAnswers(Question q, int count = 3)
    {
        var answers = new HashSet<int> { q.Result };
        while (answers.Count < count)
        {
            int delta = rng.Next(-3, 4);
            int candidate = q.Result + delta;
            if (candidate != q.Result && candidate >= 0)
                answers.Add(candidate);
        }
        return new List<int>(answers);
    }
}
