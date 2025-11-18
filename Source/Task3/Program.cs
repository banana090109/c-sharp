namespace Task3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть вік: ");
            int.TryParse(Console.ReadLine(), out int age);
            Console.WriteLine(ClassifyAge(age));

        }

        static public string ClassifyAge(int age)
        {
            if (age >= 0 && age <= 11)
            {
                return "Ви дитина";
            }

            else if (age >= 12 && age <= 17)
            {
                return "Підліток";
            }

            else if (age >= 18 && age <= 59)
            {
                return "Дорослий";
            }

            else if (age >= 60 && age <= 120)
            {
                return "Пенсіонер";
            }

            else
            {
                return "Нереальний вік";
            }

        }
    }
}
