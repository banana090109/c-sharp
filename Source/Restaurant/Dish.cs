namespace Restaurant
{
    internal class Dish : MenuItem
    {
        public double Weight { get; }
        public Dish(double cost, string name, double weight) : base(cost, name, "Страва")
        {
            Weight = weight;
        }
        public override void GetInfo()
        {
            Console.WriteLine($"{Category}: {Name} - {Cost} грн. {Weight} гм");
        }
    }
}
