namespace DeliverySystem
{
    public class Scooter : Vehicle
    {
        private int batteryCapacity;
        private double batteryLevel;

        public Scooter(string brand, int year, double mile, int batteryCapacity) : base(brand, year, mile, 45)
        {
            //this.brand = brand;
            //this.year = year;
            //mileage = mile;
            //this.maxSpeed = maxSpeed;
            this.batteryLevel = 100;
            this.batteryCapacity = batteryCapacity;
        }
        public override string GetInfo()
        {
            return $"Scooter: {brand} ({year}), Battery: {batteryLevel}% of {batteryCapacity}Ah";
        }
        public override void Move(double distance)
        {
            base.Move(distance);
            batteryLevel -= distance * 0.5;
            if (batteryLevel < 0)
                batteryLevel = 0;
        }
        public void Charge()
        {
            batteryLevel = 100;
            Console.WriteLine($"{brand} has been fully charged.");
        }
    }
}
