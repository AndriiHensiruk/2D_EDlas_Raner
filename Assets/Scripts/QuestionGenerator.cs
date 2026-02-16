using System;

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

    public static int GetWrongAnswer(Question q)
    {
        int wrong;
        do
        {
            wrong = q.Result + rng.Next(-3, 4); // випадкове відхилення
        } while (wrong == q.Result || wrong < 0);
        return wrong;
    }
}
