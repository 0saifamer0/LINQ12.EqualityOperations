using LINQTut12.Shared;

namespace LINQTut12.Equality
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunMethod1();

            RunMethod2();

            RunMethod3();

            Console.ReadKey();
        }

        static void RunMethod1()
        {
            var q1 = QuestionBank.PickOne();
            var q2 = QuestionBank.PickOne();
            var q3 = QuestionBank.PickOne();
            var q4 = QuestionBank.PickOne();

            var quiz1 = new List<Question>(new [] { q1, q2, q3, q4 });
            var quiz2 = new List<Question>(new [] { q1, q2, q3, q4 });

            var equal = quiz1.SequenceEqual(quiz2);
            Console.WriteLine($"quiz1 and quiz2 {(equal ? "are": "are not")} equal"); // equal
        }

        static void RunMethod2()
        {
            var fourQuestions = QuestionBank.GetQuestionRange(Enumerable.Range(1, 4));

            var quiz1 = fourQuestions;
            var quiz2 = fourQuestions;

            var equal = quiz1.SequenceEqual(quiz2);
            Console.WriteLine($"quiz1 and quiz2 {(equal ? "are" : "are not")} equal"); // equal
        }

        static void RunMethod3()
        {
            var quiz1 = QuestionBank.GetQuestionRange(Enumerable.Range(1, 4));
            var quiz2 = QuestionBank.GetQuestionRange(Enumerable.Range(1, 4));

            var equal = quiz1.SequenceEqual(quiz2);
            //Console.WriteLine($"quiz1 and quiz2 {(equal ? "are" : "are not")} equal"); // not equal → before overriding
            Console.WriteLine($"quiz1 and quiz2 {(equal ? "are" : "are not")} equal"); // equal → after overriding
        }
    }
}
