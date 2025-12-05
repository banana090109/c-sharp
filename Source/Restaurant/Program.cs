namespace Restaurant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurant restaurant = new Restaurant();

            restaurant.AddToMenu(new Dish(75, "їдло", 67.6));
            restaurant.AddToMenu(new Dish(75, "Їжа", 6.6));
            restaurant.AddToMenu(new Beverage(75, "Вода", 6.6));
            restaurant.AddToMenu(new Beverage(75, "Напій", 6.6));
            restaurant.AddToMenu(new Dish(5, "5", 6.6));
            restaurant.AddToMenu(new Beverage(5, "44", 6.6));
            restaurant.AddToMenu(new Beverage(55, "4", 6.6));

            restaurant.ShowMenu();

            var order = restaurant.CreateOrder(1);
            order.AddItem(restaurant.Menu[1]);
            order.AddItem(restaurant.Menu[0]);
            order.AddItem(restaurant.Menu[2]);
            order.AddItem(restaurant.Menu[3]);
            var order1 = restaurant.CreateOrder(2);
            order1.AddItem(restaurant.Menu[1]);
            order1.AddItem(restaurant.Menu[5]);
            order1.AddItem(restaurant.Menu[6]);

            Console.WriteLine($"Собі вартість першого замовлення: {order.GetTotalCost()}");
            Console.WriteLine($"Собі вартість другого замовлення: {order1.GetTotalCost()}");

            Console.WriteLine($"Статус замовлення: {order.Status}");

            order.ChangeStatus();
            order.ChangeStatus();


            order1.ChangeStatus();
            order1.ChangeStatus();
            order1.ChangeStatus();
            order1.ChangeStatus();

            restaurant.ShowAllOrders();
            order.RemoveItem(restaurant.Menu[1]);

            restaurant.ShowAllOrders();

            MenuItem item = restaurant.FindInMenu("Їжа");
            if (item != null)
                item.GetInfo();
            else
                Console.WriteLine("Таке у меню відсутнє...");


            Order order2 = restaurant.FindOrderById(0);
            if (order != null)
                order.ShowInfo();
            else
                Console.WriteLine("Такого замовлення не було...");
        }
    }
}
