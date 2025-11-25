namespace SmartHomeSystem
{
    public interface IEnergyConsumer
    {
        string DeviceName { get; }
        int PowerConsumption { get; }

        double GetEnergyUsage(int hours);
        
            //енергія = потужність (Вт) × години / 1000
            //Якщо пристрій вимкнений (IsOn == false), метод повертає 0.
        
    }
}
