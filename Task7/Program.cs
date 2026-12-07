// 5 студентке арналған массив
const int studentCount = 5;

STUDENT[] students = new STUDENT[studentCount];

// Студенттер туралы мәлімет енгізу
for (int i = 0; i < studentCount; i++)
{
    Console.WriteLine($"\n===== {i + 1}-студент =====");

    Console.Write("Аты-жөні: ");
    students[i].FullName = Console.ReadLine() ?? "";

    Console.Write("Топ нөмірі: ");
    students[i].GroupNumber = Console.ReadLine() ?? "";

    students[i].Grades = new int[5];

    // 5 бағаны енгізу
    for (int j = 0; j < 5; j++)
    {
        int grade;

        Console.Write($"{j + 1}-баға: ");

        while (!int.TryParse(Console.ReadLine(), out grade))
        {
            Console.Write("Қате! Бүтін сан енгізіңіз: ");
        }

        students[i].Grades[j] = grade;
    }
}

// Студенттер кестесін шығару
Console.WriteLine("\n========== СТУДЕНТТЕР КЕСТЕСІ ==========");

Console.WriteLine(
    "{0,-4} | {1,-25} | {2,-12} | {3}",
    "№", "Аты-жөні", "Тобы", "Бағалары"
);

Console.WriteLine(new string('-', 75));

for (int i = 0; i < studentCount; i++)
{
    Console.WriteLine(
        "{0,-4} | {1,-25} | {2,-12} | {3}",
        i + 1,
        students[i].FullName,
        students[i].GroupNumber,
        string.Join(", ", students[i].Grades)
    );
}

// STUDENT құрылымы
struct STUDENT
{
    public string FullName;
    public string GroupNumber;
    public int[] Grades;
}
