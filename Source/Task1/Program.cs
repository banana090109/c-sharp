namespace Task1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть число: ");
            if (int.TryParse(Console.ReadLine(), out int number))
                Console.WriteLine(GetMessage(number));
            else
                Console.WriteLine("Це не число");
        }

        static public bool IsEven(int number)
        {
            if (number % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static public string GetMessage(int number)
        {
            if (IsEven(number))
            {
                return "Двері відкриваються!";
            }
            else
            {
                return "Двері зачинені...";
            }
        }
    }
}
