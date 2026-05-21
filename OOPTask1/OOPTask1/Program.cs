using System;
using System.Text;

namespace OOPTask1
{
    class Product
    {
        public string Name{ get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public int ShelfLifeDays { get; set; }
        public DateTime ProductionDate { get; set; }

        public Product(string name, string manufacturer, decimal price, int shelfLifeDays, DateTime productionDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ShelfLifeDays = shelfLifeDays;
            ProductionDate = productionDate;
        }

        public override string ToString()
        {
            DateTime expiryDate = ProductionDate.AddDays(ShelfLifeDays);

            return $"Товар: {Name}\n" +
                   $"Производитель: {Manufacturer}\n" +
                   $"Цена: {Price:F2} руб.\n" +
                   $"Дата производства: {ProductionDate:dd.MM.yyyy}\n" +
                   $"Срок годности: {ShelfLifeDays} дней (Годен до: {expiryDate:dd.MM.yyyy})";
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine(" Введите данные о товаре ");

            Console.Write("Наименование: ");
            string name = Console.ReadLine();

            Console.Write("Производитель: ");
            string manufacturer = Console.ReadLine();

            Console.Write("Цена: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price)) return;

            Console.Write("Срок годности: ");
            if (!int.TryParse(Console.ReadLine(), out int shelfLife)) return;

            Console.Write("Дата производства: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime prodDate)) return;

            Product myProduct = new Product(name, manufacturer, price, shelfLife, prodDate);

            Console.WriteLine("\n Информация о товаре ");
            Console.WriteLine(myProduct);
        }
    }
}