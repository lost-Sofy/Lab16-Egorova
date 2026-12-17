Console.Write("Сколько студентов в группе: ")
int studentsCount = int.Parse(Console.ReadLine());
int[] grades = new int[studentsCount];
int sum = 0;

for (int i = 0; i < grades.Length; i++) {
    Console.Write($"Оценка студента {i + 1}: ")
    grades = int.Parse(Console.ReadLine());
    sum += grades;
}

foreach (int grade in grades) {
    Console.WriteLine(grade);
}

Console.WriteLine($"Средний балл группы: {(double)sum / grades.Length}");

/* Step 2 */
Console.WriteLine();
int[] points = { 4, 6, 3, 7, 9 };

for (int i = 0; i < points.Length; i++) {
    if (points[i] < 10)
    points[i] = points[i] + 1;
}

foreach (int point in points) {
    Console.WriteLine(point);
}