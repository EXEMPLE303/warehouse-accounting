using System;
using System.Collections.Generic;

namespace Warehouse
{
    /// <summary>Товар на складе.</summary>
    public class Product
    {
        public string Name { get; set; } = string.Empty; // Название товара
        public int Quantity { get; set; }                // Количество на складе
        public decimal Price { get; set; }               // Цена за единицу

        public override string ToString()
            => $"{Name,-20} {Quantity,6} шт. {Price,10:F2} руб.";
    }

    /// <summary>Склад: хранение товаров в List<Product> (без базы данных).</summary>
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
                Console.WriteLine($"Товар \"{product.Name}\" добавлен.");
            }
        }

        /// <summary>Изменить количество товара (+ приход / - расход).</summary>
        public bool ChangeQuantity(string name, int delta)
        {
            Product? product = Find(name);
            if (product == null)
            {
                Console.WriteLine($"Товар \"{name}\" не найден.");
                return false;
            }

            int newQuantity = product.Quantity + delta;
            if (newQuantity < 0)
            {
                Console.WriteLine($"Недостаточно товара: на складе {product.Quantity}, списать хотят {-delta}.");
                return false;
            }

            product.Quantity = newQuantity;
            Console.WriteLine($"Товар \"{product.Name}\": количество изменено на {newQuantity}.");
            return true;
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
                    case "1": AddProduct(); break;       // Добавление товара
                    case "2": ChangeQuantity(); break;   // Изменение количества
                    case "3": ShowRemains(); break;      // Просмотр остатков
                    case "0": Console.WriteLine("Пока!"); return;
                    default: Console.WriteLine("Нет такого пункта, выберите 1, 2, 3 или 0."); break;
                }
                Console.WriteLine();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("===== СКЛАДСКОЙ УЧЁТ =====");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Изменить количество");
            Console.WriteLine("3. Просмотр остатков");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");
        }

        // Пункт 1: добавление товара
        private static void AddProduct()
        {
            Console.Write("Название товара: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name)) { Console.WriteLine("Название не может быть пустым."); return; }

            int quantity = ReadInt("Количество: ");
            if (quantity <= 0) { Console.WriteLine("Количество должно быть больше нуля."); return; }

            decimal price = ReadDecimal("Цена за единицу: ");
            if (price < 0) { Console.WriteLine("Цена не может быть отрицательной."); return; }

            Storage.Add(new Product { Name = name, Quantity = quantity, Price = price });
        }

        // Пункт 2: изменение количества
        private static void ChangeQuantity()
        {
            Console.Write("Название товара: ");
            string name = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name)) { Console.WriteLine("Название не может быть пустым."); return; }

            Console.WriteLine("Введите число: со знаком + (приход) или - (расход), например 5 или -3");
            int delta = ReadInt("Изменение: ");
            if (delta == 0) { Console.WriteLine("Нужно ненулевое число."); return; }

            Storage.ChangeQuantity(name, delta);
        }

        // Пункт 3: просмотр остатков
        private static void ShowRemains()
        {
            if (Storage.All.Count == 0) { Console.WriteLine("Склад пуст."); return; }

            Console.WriteLine($"{"Товар",-20} {"Кол-во",8} {"Цена",12}");
            Console.WriteLine(new string('-', 44));
            foreach (Product p in Storage.All) Console.WriteLine(p);
            Console.WriteLine(new string('-', 44));
            Console.WriteLine($"Всего позиций: {Storage.All.Count}");
        }

        // Вспомогательный ввод с проверкой
        private static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return int.TryParse(input, out int value) ? value : 0;
        }

        private static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return decimal.TryParse(input, out decimal value) ? value : -1;
        }
    }
}