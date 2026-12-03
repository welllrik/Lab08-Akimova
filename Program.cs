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

