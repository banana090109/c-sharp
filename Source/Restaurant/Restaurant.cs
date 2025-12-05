namespace Restaurant
{
    internal class Restaurant
    {
        public List<MenuItem> Menu = new List<MenuItem>();
        public List<Order> Orders = new List<Order>();

        public void AddToMenu(MenuItem item)
        {
            Menu.Add(item);
        }
        public void ShowMenu()
        {
            Console.WriteLine("======МЕНЮ======\n");
            foreach (var item in Menu)
            {
                item.GetInfo();
            }
        }
        public Order CreateOrder(int tableNumber)
        {
            Order order = new Order(tableNumber);
            Orders.Add(order);
            Console.WriteLine($"Нове замовлення для столика #{tableNumber}");
            return order;
        }
        public void ShowAllOrders()
        {
            Console.WriteLine("Замовлення:");
            foreach (var order in Orders)
            {
                order.ShowInfo();
            }
        }
        public Order? FindOrderById(int id)
        {
            foreach (var order in Orders)
            {
                if (order.Id == id)
                {
                    return order;
                }
            }
            return null;
        }
        public MenuItem? FindInMenu(string name)
        {
            foreach (var item in Menu)
            {
                if (item.Name == name)
                {
                    return item;
                }
            }
            return null;
        }
    }
}




