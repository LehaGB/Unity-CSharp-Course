using System;
using System.Collections.Generic;

namespace CSharpCourse.Module01_Fundamentals.Lesson06_Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            InitializeInventory();

            List<string> chestLoot = OpenChest();

            PrintCollection("---Открыте сундука---", chestLoot);
        }

        // Часть 1: Фиксированный инвентарь (Массив).
        static void InitializeInventory()
        {
            Console.WriteLine("--- Инвентарь (Массив) ---");
            string[] inventory = { "Меч", "Щит", "Зелье здоровья" };
     
            for (int i = 0; i < inventory.Length; i++)
            {
                Console.WriteLine($"Слот {i} : {inventory[i]}");
            }   
        }

        // Часть 2: Динамический лут (Список).
        static List<string> OpenChest()
        {
            List<string> loot = new List<string>();
            loot.Add("Золотая монета");
            loot.Add("Старый свиток");
            loot.Add("Ржавый ключ");

            loot.Remove("Старый свиток");
       
            return loot;
        }

        static void PrintCollection(string title, List<string> collection)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            foreach (string item in collection)
            {
                Console.WriteLine($"Найдено: {item}");
            }
        }
    }
}
