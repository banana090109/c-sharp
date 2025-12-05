namespace Restaurant
{
    internal class Order 
    {
        private static int _index = 0;

        public int Id { get; }
        public int TableNumber { get; }
        public OrderStatus Status { get; private set; }
        public List<MenuItem> Items { get; }

        public Order(int tableNumber) 
        {
            Id = _index++;
            Items = new List<MenuItem>();
            Status = OrderStatus.New;
            TableNumber = tableNumber;
        }
        public void AddItem(MenuItem item)
        {
            Items.Add(item);
        }
        public void RemoveItem(MenuItem item)
        {
            Items.Remove(item);
        }
        public double GetTotalCost()
        {
            double totalCost = 0;

            foreach (var item in Items)
            {
                totalCost += item.Cost;
            }
            return totalCost;
        } 
        public void ChangeStatus()
        {
            if (Status == OrderStatus.New)
            {
                Status = OrderStatus.InProgress;
                Console.WriteLine("\nЗамовлення у процесі");
            }
            else if (Status == OrderStatus.InProgress)
            {
                Status = OrderStatus.Ready;
                Console.WriteLine("\nЗамовлення готове");
            }
            else if (Status == OrderStatus.Ready)
            {
                Status = OrderStatus.Paid;
                Console.WriteLine("\nЗамовлення оплачено\n");
            }
            else
            {
                Console.WriteLine("\nЗамовлення уже давно опрацьоване");
            }

            //Status++;
            //Console.WriteLine($"Status changed: {Status}");
        }
        public void ShowInfo()
        {
            Console.WriteLine($"{Id}.Стіл: {TableNumber}, загальна вартість:{GetTotalCost()} грн. | Cтатус: {Status}");
            foreach (var item in Items)
            {
                item.GetInfo();
            }
        }
    }
}
