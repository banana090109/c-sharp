namespace Task2
{
    public class Program
    {
        static Random random = new Random(); //генерує малу кількість тікетів

        static void Main(string[] args)
        {
            int[] numbers = GenerateRandomArray(10, -50, 50);
            Console.WriteLine("Ваш масив:");
            Console.WriteLine(ShowArray(numbers));
            Console.WriteLine("\nСума масиву: " + GetSum(numbers));
            Console.WriteLine("Мін. значення масиву: " + GetMin(numbers));
            Console.WriteLine("Макс. значення масиву: " + GetMax(numbers));
            Console.WriteLine("Середнє значення масиву: " + GetAverage(numbers));
        }


        public static int[] GenerateRandomArray(int size, int min, int max)
        {

            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(min, max);
            }

            return array;
        }

        public static int GetSum(int[] numbers)
        {
            int sum = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            return sum;
        }

        static public double GetAverage(int[] numbers)
        {
            return (double)GetSum(numbers) / numbers.Length;
        }

        static public int GetMin(int[] numbers)
        {
            int min = numbers[0];

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                }
            }

            return min;
        }

        static public int GetMax(int[] numbers)
        {
            int max = numbers[0];

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            return max;
        }

        public static string ShowArray(int[] array)
        {
            string arrayString = "";

            for (int i = 0; i < array.Length; i++)
            {
                if (i == array.Length - 1)
                    arrayString += array[i];
                else
                    arrayString += $"{array[i]}, ";
            }

            return arrayString;
        }
    }
}
