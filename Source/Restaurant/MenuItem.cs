namespace Restaurant
{
    public abstract class MenuItem
    {
        private static int _index = 0;

        public int Id { get; }
        public double Cost { get; }
        public string Name { get; }
        public string Category { get; }

        public MenuItem (double cost, string name, string category)
        {
            Id = _index++;
            Cost = cost;
            Name = name;
            Category = category;
        }

        public abstract void GetInfo();
    }
}
