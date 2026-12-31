// Задача 1: Таблица умножения
Console.WriteLine("Таблица умножения:");

const int MaxNumber = 10;

for (int i = 1; i <= MaxNumber; i++)
{
    for (int j = 1; j <= MaxNumber; j++)
    {
        Console.WriteLine($" {i} x {j} = {i * j}");
    }
    Console.WriteLine();
}

// Задача 2: Симуляция боя с циклом while
Console.WriteLine("Симуляция боя:");

const int HealthThresholdDead = 0;

int playerHealth = 100;
int enemyHealth = 80;
int round = 1;

 const int PlayerDamage = 15;
 const int EnemyDamage = 20;

if(PlayerDamage  < 0 || EnemyDamage < 0)
{
    Console.WriteLine("Ошибка: Урон не может быть отрицательным!");
    return; 
}

while (playerHealth > HealthThresholdDead && enemyHealth > HealthThresholdDead)
{
    Console.WriteLine($"\n--- Раунд {round} ---");

    enemyHealth -= PlayerDamage;
    Console.WriteLine($"Игрок наносит {PlayerDamage} урона. (Враг HP: {enemyHealth})");

    if(enemyHealth <= HealthThresholdDead)
    {
        Console.WriteLine("Враг побежден!");
        break;
    }

    playerHealth -= EnemyDamage;
    Console.WriteLine($"Враг наносит {EnemyDamage} урона. (Игрок HP: {playerHealth})");

    if (playerHealth <= HealthThresholdDead)
    {
        Console.WriteLine("Игрок побежден!");
        break;
    }
    round++;
}
Console.WriteLine($"\nБой завершен за {round} раундов.");
if (playerHealth > HealthThresholdDead)
{
    Console.WriteLine("Победитель: Игрок");
}
else if (enemyHealth > HealthThresholdDead)
{
    Console.WriteLine("Победитель: Враг");
}
else
{
    Console.WriteLine("Ничья (оба погибли одновременно)");
}

Console.WriteLine();
// Задача 3: Фильтрация чисел с continue
Console.WriteLine("Фильтрация чисел: ");

int maxNumber = 20;
int numberToSkip = 15;
for (int i = 1; i <= maxNumber; i++)
{
    if(i % 2 == 0)
    {
        continue;
    }
    if(i == numberToSkip)
    {
        continue;
    }
    Console.Write($"{i}, ");
}
