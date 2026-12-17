// Console.Write("Сколько студентов в группе: ")
// int studentsCount = int.Parse(Console.ReadLine());
// int[] grades = new int[studentsCount];
// int sum = 0;

// for (int i = 0; i < grades.Length; i++) {
//     Console.Write($"Оценка студента {i + 1}: ")
//     grades = int.Parse(Console.ReadLine());
//     sum += grades;
// }

// foreach (int grade in grades) {
//     Console.WriteLine(grade);
// }

// Console.WriteLine($"Средний балл группы: {(double)sum / grades.Length}");

// /* Step 2 */
// Console.WriteLine();
// int[] points = { 4, 6, 3, 7, 9 };

// for (int i = 0; i < points.Length; i++) {
//     if (points[i] < 10)
//     points[i] = points[i] + 1;
// }

// foreach (int point in points) {
//     Console.WriteLine(point);
// }

/* Step 3 */
int[] grades = { 2, 4, 5, 4, 3, 5 };

for (int i = 0; i < grades.Length - 1; i++) {
    for (int j = 0; j < grades.Length - 1 - i; j++) {
        if (grades[j] < grades[j + 1]) {
            int temp = grades[j];
            grades[j] = grades[j + 1];
            grades[j + 1] = temp;
        }
    }
    
}

foreach (int grade in grades) {
    Console.WriteLine(grade);
}

/* Step 4 */
Console.WriteLine();
int[] GenerateScheduleSlots(int lessonsCount) {
    int[] slots = new int[lessonsCount];

    for (int i = 0; i < lessonsCount; i++) {
        slots[i] = i + 1;
    }

    return slots;
}

int[] GenerateEvenSlots(int lessonsCount) {
    int[] slots = new int[lessonsCount];

    for (int i = 0; i < lessonsCount; i++) {
        slots[i] = (i + 1) * 2;
    }

    return slots;
}

int[] slots = GenerateScheduleSlots(6);

foreach (int slot in slots) {
    Console.WriteLine(slot);
}

Console.WriteLine("--- Чётные номера уроков ---");

int[] evenSlots = GenerateEvenSlots(6);

foreach (int slot in evenSlots) {
    Console.WriteLine(slot);
}

/* Step 5 */
Console.WriteLine();
