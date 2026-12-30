const int HealthThresholdDead = 0;
const int HealthThresholdWounded = 50;

int playerHealth = 80;
int enemyDamage = -10;
bool hasShield = false;
bool isEnemyAlive = true;


Console.WriteLine("--- Начало боя ---");

if(!isEnemyAlive)
{
    Console.WriteLine("Враг уже мертв, бой не начинается.");
    return;
}
if (enemyDamage < HealthThresholdDead)
{
    Console.WriteLine("Ошибка: Урон не может быть отрицательным!");
    return;
}
if (hasShield)
{
    Console.WriteLine("Щит поглотил весь урон! Здоровье не изменилось.");
}
else
{
    playerHealth -= enemyDamage;
    Console.WriteLine($"Враг нанес удар! Получено {enemyDamage} урона.");
}



if (playerHealth <= HealthThresholdDead)
{
    Console.WriteLine($"Вы проиграли! Здоровье упало до {playerHealth} или ниже.");
}
else if(playerHealth < HealthThresholdWounded)
{
    Console.WriteLine($"Вы ранены! Осталось здоровья: {playerHealth}. Нужна аптечка.");
}
else
{
    Console.WriteLine($"Вы в отличной форме! Здоровье: {playerHealth}.");
}