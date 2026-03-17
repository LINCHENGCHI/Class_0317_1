namespace _20260317
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe, tom, mary;
            mary = new Test();
            joe = new Test();

            joe.Mid = 80;
            joe.final = 90;

            mary.Mid = 60;
            mary.final = 66;

            Console.WriteLine("Joe的成績為" + joe.GetAvg());
            tom = joe;
            
            Console.WriteLine("Joe的成績為" + joe.GetAvg());
            joe.SetGrade(99, 100);
            Console.WriteLine("tom的成績為" + joe.GetAvg());
        }
    }
}
