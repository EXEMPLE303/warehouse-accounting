using System;
using System.Collections.Generic;
using System.Linq;

namespace Warehouse
{
    /// <summary>Товар на складе.</summary>
    public class Product
    {
        public string Name { get; set; } = string.Empty; // Название товара
        public int Quantity { get; set; }                // Количество на складе
        public decimal Price { get; set; }               // Цена за единицу

        /// <summary>Общая стоимость данного товара (количество × цена).</summary>
        public decimal TotalCost => Quantity * Price;

        public override string ToString()
            => $"{Name,-20} {Quantity,6} шт. {Price,10:F2} руб.";
    }

    /// <summary>Склад: хранение товаров в List&lt;Product&gt; (без базы данных).</summary>
    public class Storage
    {
        private readonly List<Product> _products = new List<Product>();

        public IReadOnlyList<Product> All => _products;

        /// <summary>Найти товар по названию (регистронезависимо) или null.</summary>
        public Product? Find(string name)
            => _products.Find(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

        /// <summary>Добавить товар. Если такой уже есть — увеличиваем количество.</summary>
        public void Add(Product product)
        {
            Product? existing = Find(product.Name);
            if (existing != null)
            {
                existing.Quantity += product.Quantity;
                Console.WriteLine($"Товар \"{product.Name}\" уже был в списке — количество увеличено до {existing.Quantity}.");
            }
            else
            {
                _products.Add(product);
                Console.WriteLine($"Товар \"{product.Name}\" добавлен на склад.");
            }
        }

        /// <summary>Изменить количество товара (+ приход / - расход).</summary>
        public bool ChangeQuantity(string name, int delta)
        {
            Product? product = Find(name);
            if (product == null)
            {
                Console.WriteLine($"Товар \"{name}\" не найден на складе.");
                return false;
            }

            int newQuantity = product.Quantity + delta;
            if (newQuantity < 0)
            {
                Console.WriteLine($"Недостаточно товара \"{name}\": на складе {product.Quantity} шт., хотят списать {-delta} шт.");
                return false;
            }

            product.Quantity = newQuantity;
            Console.WriteLine($"Товар \"{product.Name}\": новое количество — {newQuantity} шт.");
            return true;
        }

        /// <summary>Удалить товар по названию.</summary>
        public bool Remove(string name)
        {
            Product? product = Find(name);
            if (product == null)
            {
                Console.WriteLine($"Товар \"{name}\" не найден на складе.");
                return false;
            }

            _products.Remove(product);
            Console.WriteLine($"Товар \"{product.Name}\" удалён со склада.");
            return true;
        }

        /// <summary>Поиск товаров по части названия (регистронезависимо).</summary>
        public List<Product> Search(string query)
        {
            return _products
                .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public static class Program
    {
        private static readonly Storage Storage = new Storage();

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                PrintMenu();
                string key = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.WriteLine();

                switch (key)
                {
                    case "1": AddProduct(); break;          // Функция 1: Добавление товара
                    case "2": ChangeQuantity(); break;      // Функция 2: Изменение количества (приход/расход)
                    case "3": ShowRemains(); break;         // Функция 3: Просмотр остатков
                    case "0":
                        Console.WriteLine("Завершение работы. Пока!");
                        return;
                    default:
                        Console.WriteLine("Нет такого пункта меню. Выберите 1, 2, 3 или 0.");
                        break;
                }
                Console.WriteLine();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("       СКЛАДСКОЙ УЧЁТ       ");
            Console.WriteLine("=============================");
            Console.WriteLine("1. Добавить товар на склад");
            Console.WriteLine("2. Изменить количество (приход / расход)");
            Console.WriteLine("3. Просмотр остатков на складе");
            Console.WriteLine("0. Выход");
            Console.WriteLine("-----------------------------");
            Console.Write("Ваш выбор: ");
        }

        // ============================
        // Функция 1: Добавление товара
        // ============================
        private static void AddProduct()
        {
            Console.WriteLine("--- Добавление товара ---");

            string name = ReadNonEmptyString("Название товара: ");
            if (name == null) return;

            int quantity = ReadPositiveInt("Количество (шт): ");
            if (quantity <= 0) return;

            decimal price = ReadNonNegativeDecimal("Цена за единицу (руб): ");
            if (price < 0) return;

            Storage.Add(new Product { Name = name, Quantity = quantity, Price = price });
        }

        // ============================================
        // Функция 2: Изменение количества (приход/расход)
        // ============================================
        private static void ChangeQuantity()
        {
            Console.WriteLine("--- Изменение количества ---");

            string name = ReadNonEmptyString("Название товара: ");
            if (name == null) return;

            Console.WriteLine("Введите число: положительное — приход, отрицательное — расход.");
            Console.WriteLine("Например: 10 (приход 10 шт.) или -5 (расход 5 шт.)");

            int delta = ReadNonZeroInt("Изменение количества: ");
            if (delta == 0) return;

            Storage.ChangeQuantity(name, delta);
        }

        // ==============================
        // Функция 3: Просмотр остатков
        // ==============================
        private static void ShowRemains()
        {
            Console.WriteLine("--- Остатки на складе ---");

            if (Storage.All.Count == 0)
            {
                Console.WriteLine("Склад пуст. Добавьте товары.");
                return;
            }

            Console.WriteLine($"{"Товар",-20} {"Кол-во",8} {"Цена",12} {"Сумма",14}");
            Console.WriteLine(new string('-', 58));

            decimal totalSum = 0;
            int totalItems = 0;

            foreach (Product p in Storage.All)
            {
                Console.WriteLine(p);
                totalSum += p.TotalCost;
                totalItems += p.Quantity;
            }

            Console.WriteLine(new string('-', 58));
            Console.WriteLine($"Всего позиций: {Storage.All.Count}");
            Console.WriteLine($"Общее кол-во:  {totalItems} шт.");
            Console.WriteLine($"Общая стоимость: {totalSum:F2} руб.");
        }

        // ============================
        // Вспомогательные методы ввода
        // ============================

        /// <summary>Считывает непустую строку. Возвращает null при пустом вводе.</summary>
        private static string? ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;
                Console.WriteLine("Ошибка: значение не может быть пустым. Попробуйте снова.");
            }
        }

        /// <summary>Считывает целое положительное число. Возвращает 0 при ошибке.</summary>
        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value) && value > 0)
                    return value;
                Console.WriteLine("Ошибка: введите целое число больше нуля.");
            }
        }

        /// <summary>Считывает целое ненулевое число. Возвращает 0 при ошибке.</summary>
        private static int ReadNonZeroInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value) && value != 0)
                    return value;
                Console.WriteLine("Ошибка: введите целое число, не равное нулю.");
            }
        }

        /// <summary>Считывает неотрицательное десятичное число. Возвращает -1 при ошибке.</summary>
        private static decimal ReadNonNegativeDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (decimal.TryParse(input, out decimal value) && value >= 0)
                    return value;
                Console.WriteLine("Ошибка: введите число >= 0.");
            }
        }
    }
}
