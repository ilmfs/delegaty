using System;

namespace z1
{
    public delegate void OrderHandler(string order);
    public class CookOrder
    {
        public void Cook(string order)
        {
            Console.WriteLine($"повар готовит: {order}");
        }
    }
    public class DeliverOrder
    {
        public void Deliver(string order)
        {
            Console.WriteLine($"курьер доставляет: {order}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            CookOrder cook = new CookOrder();
            DeliverOrder deliver = new DeliverOrder();
            OrderHandler handler = cook.Cook;
            Console.WriteLine("обработка заказа №1");
            handler("пицца маргарита");
            handler = deliver.Deliver;
            Console.WriteLine("\nОбработка заказа №2");
            handler("пицца маргарита");
            Console.WriteLine("\nкомбинированная обработка заказа №3");
            handler = cook.Cook;
            handler += deliver.Deliver;
            handler("суши сет");
            Console.WriteLine("\nработа завершена.");
        }
    }
}
