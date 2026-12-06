int lessonNumber = 5;
int lastLesson = 1;

while (lessonNumber >= lastLesson)
{
    Console.WriteLine($"Пара {lessonNumber}");
    lessonNumber--;
}

Console.WriteLine("Пары закончились");




Console.WriteLine("Вводите оценки по одной, для завершения введите -1:");
int grade = int.Parse(Console.ReadLine());
int count = 0;

while (grade != -1)
{
    Console.WriteLine($"Оценка принята: {grade}");
    count++;
    grade = int.Parse(Console.ReadLine());
}

Console.WriteLine($"Введено оценок: {count}");
Console.WriteLine("Ввод завершён");


int sum = 0;
int aaa = 0;
int max = 0;

Console.WriteLine("Вводите оценки, для завершения введите -1:");
int bbb = int.Parse(Console.ReadLine());

while (bbb != -1)
{
    sum += bbb;
    aaa++;

    if (bbb > max)
    {
        max = bbb;
    }

    bbb = int.Parse(Console.ReadLine());
}

if (aaa > 0)
{
    Console.WriteLine($"Средний балл: {(double)sum / aaa}");
    Console.WriteLine($"Наибольшая оценка: {max}");
}
else
{
    Console.WriteLine("Оценок не было введено");
}


string correctPassword = "qwerty123";
int failedAttempts = 0;

while (true)
{
    Console.Write("Введите пароль от личного кабинета: ");
    string password = Console.ReadLine();

    if (password == correctPassword)
    {
        Console.WriteLine("Доступ разрешён");
        break;
    }

    Console.WriteLine("Неверный пароль, попробуйте снова");
    failedAttempts++;
}

Console.WriteLine($"Неудачных попыток: {failedAttempts}");



string answer;

do
{
    Console.Write("Введите дату посещения (например, 01.09): ");
    string date = Console.ReadLine();
    Console.WriteLine($"Запись добавлена: {date}");
    Console.Write("Добавить ещё одну запись? (да/нет): ");
    answer = Console.ReadLine();
} while (answer == "да");

Console.WriteLine("Дневник сохранён");


int n = 7;

Console.WriteLine($"Таблица умножения на {n}:");

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{n} x {i} = {n * i}");
}


Console.WriteLine("Вводите имена, для завершения введите «конец»:");
string name = Console.ReadLine()!;
int nameCount = 0;

while (name != "конец")
{
    Console.WriteLine($"Принято: {name}");
    nameCount++;
    name = Console.ReadLine()!;
}

Console.WriteLine($"Введено имён: {nameCount}");





Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname)) {
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");


Console.WriteLine("Вводите символы по одному, для завершения введите q:");
string input = Console.ReadLine()!;
int charCount = 0;

while (input != "q")
{
    charCount++;
    input = Console.ReadLine()!;
}

Console.WriteLine($"Введено символов: {charCount}");


Console.Write("Введите целое положительное число: ");
int number = int.Parse(Console.ReadLine()!);
int digits = 0;

while (number != 0)
{
    number /= 10;
    digits++;
}

Console.WriteLine($"Количество цифр: {digits}");