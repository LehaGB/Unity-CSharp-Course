using System;

namespace CSharpCourse.Module01_Fundamentals.Lesson05_Methods
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Симуляция боя с методами ---");

            int playerHealth = 10;
            int enemyHealth = 80;
            int round = 1;

            const int PlayerDamage = 15;
            const int EnemyDamage = 20;

            // Валидация
            if (PlayerDamage < 0 || EnemyDamage < 0)
            {
                Console.WriteLine("Ошибка: Урон не может быть отрицательным!");
                return;
            }

            // Цикл боя
            while (!IsDead(playerHealth) && !IsDead(enemyHealth))
            {
                PrintBattleRound(round, playerHealth, enemyHealth);

                // Игрок атакует
                Console.WriteLine($"Игрок атакует и наносит {PlayerDamage} урона!");
                enemyHealth = CalculateNewHealth(enemyHealth, PlayerDamage);

                // Guard Clause 1: проверка после атаки игрока
                if (IsDead(enemyHealth))
                {
                    Console.WriteLine("Враг повержен до того, как успел ответить!");
                    break;
                }

                // Враг атакует
                Console.WriteLine($"Враг атакует и наносит {EnemyDamage} урона!");
                playerHealth = CalculateNewHealth(playerHealth, EnemyDamage);

                // ✅ Guard Clause 2: проверка после атаки врага (ИСПРАВЛЕНО!)
                if (IsDead(playerHealth))
                {
                    Console.WriteLine("Игрок пал в бою!");
                    break;
                }

                round++;
                Console.WriteLine(new string('-', 20));
            }

            PrintWinner(playerHealth, enemyHealth, round);

            Console.ReadLine();
        }

        static int CalculateNewHealth(int currentHealth, int damage)
        {
            return Math.Max(0, currentHealth - damage);
        }

        static bool IsDead(int health)
        {
            return health <= 0;
        }

        static void PrintBattleRound(int round, int playerHealth, int enemyHealth)
        {
            Console.WriteLine($"\n=== РАУНД {round} ===");
            Console.WriteLine($"Здоровье Игрока: {playerHealth} | Здоровье Врага: {enemyHealth}");
        }

        static void PrintWinner(int playerHealth, int enemyHealth, int round)
        {
            Console.WriteLine($"\n=== БОЙ ЗАВЕРШЕН ЗА {round} РАУНДОВ ===");

            if (IsDead(playerHealth) && IsDead(enemyHealth))
            {
                Console.WriteLine("Ничья! Оба погибли в последнем ударе.");
            }
            else if (IsDead(enemyHealth))
            {
                Console.WriteLine("Победитель: ИГРОК!");
            }
            else
            {
                Console.WriteLine("Победитель: ВРАГ!");
            }
        }
    }
}