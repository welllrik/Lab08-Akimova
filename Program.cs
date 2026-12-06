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