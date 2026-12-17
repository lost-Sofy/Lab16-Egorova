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

// /* Step 3 */
// int[] grades = { 2, 4, 5, 4, 3, 5 };

// for (int i = 0; i < grades.Length - 1; i++) {
//     for (int j = 0; j < grades.Length - 1 - i; j++) {
//         if (grades[j] < grades[j + 1]) {
//             int temp = grades[j];
//             grades[j] = grades[j + 1];
//             grades[j + 1] = temp;
//         }
//     }
    
// }

// foreach (int grade in grades) {
//     Console.WriteLine(grade);
// }

// /* Step 4 */
// Console.WriteLine();
// int[] GenerateScheduleSlots(int lessonsCount) {
//     int[] slots = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++) {
//         slots[i] = i + 1;
//     }

//     return slots;
// }

// int[] GenerateEvenSlots(int lessonsCount) {
//     int[] slots = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++) {
//         slots[i] = (i + 1) * 2;
//     }

//     return slots;
// }

// int[] slots = GenerateScheduleSlots(6);

// foreach (int slot in slots) {
//     Console.WriteLine(slot);
// }

// Console.WriteLine("--- Чётные номера уроков ---");

// int[] evenSlots = GenerateEvenSlots(6);

// foreach (int slot in evenSlots) {
//     Console.WriteLine(slot);
// }

// /* Step 5 */
// Console.WriteLine();
// int[] grades = { 4, 5, 3, 5, 4, 2 };
// Array.Sort(grades);

// foreach (int grade in grades) {
//     Console.WriteLine(grade);
// }

// /* Task A */
// Console.WriteLine();
// int n = int.Parse(Console.ReadLine());
// int[] squares = new int[n];

// for (int i = 0; i < n; i++) {
//     squares[i] = (i + 1) * (i + 1);
// }

// foreach (int square in squares) {
//     Console.WriteLine(square);
// }

// /* Task B */
// Console.WriteLine();
// int[] numbers = { 5, -3, 8, -1, 0, -7, 4 };

// for (int i = 0; i < numbers.Length; i++) {
//     if (numbers[i] < 0) {
//         numbers[i] = 0;
//     }
// }

// foreach (int number in numbers) {
//     Console.WriteLine(number);
// }

/*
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
*/

/* Variant 7 */
Console.WriteLine();
int[] SquareAll(int[] numbers) {
    int[] result = new int[numbers.Length];

    for (int i = 0; i < numbers.Length; i++) {
        result[i] = numbers[i] * numbers[i];
    }

    return result;
}

int[] original = { 2, -3, 4, 5, 0 };
int[] squared = SquareAll(original);

foreach (int num in squared) {
    Console.WriteLine(num);
}

/* Variant 10 */
Console.WriteLine();
int[] numbers = { 4, 9, 2, 9, 7, 5 };

Array.Sort(numbers);

int max = numbers[numbers.Length - 1];
bool found = false;

for (int i = numbers.Length - 2; i >= 0; i--) {
    if (numbers[i] < max) {
        Console.WriteLine($"Второе по величине число: {numbers[i]}");
        found = true;
        break;
    }
}

if (!found) {
    Console.WriteLine("Второго по величине числа нет");
}

