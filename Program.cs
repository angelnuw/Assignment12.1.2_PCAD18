namespace Assignment12._1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List n1 = new List(1);
            n1.next = new List(2);
            n1.next.next = new List(2);
            n1.next.next.next = new List(1);

            var checker = new PalChecker();
            Console.WriteLine(checker.IsPalindrome(n1)); // true

            // Example 2: head = [1,2]
            List m1 = new List(1);
            m1.next = new List(2);
            Console.WriteLine(checker.IsPalindrome(m1));
        }
    }
}
