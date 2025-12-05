namespace Restaurant
{
    public class Beverage : MenuItem
    {
        public double Volume { get; }
        public Beverage(double cost, string name, double volume) : base(cost, name, "Напій")
        {
            Volume = volume;
        }
        public override void GetInfo()
        {
            Console.WriteLine($"{Category}: {Name} - {Cost} грн. {Volume} мл");
        }
    }
}
