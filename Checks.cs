// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        int[,] seats = ClassRoom.Seats;

        Check("CountConflicts(класс)", SeatConflicts.CountConflicts(seats), 5);
        Check("CountConflicts(1 1 / 1 1)", SeatConflicts.CountConflicts(new[,] { { 1, 1 }, { 1, 1 } }), 4);
        Check("CountConflicts(1 2 / 2 1, по диагонали)", SeatConflicts.CountConflicts(new[,] { { 1, 2 }, { 2, 1 } }), 0);
        Check("CountConflicts(0 0 / 0 0, пустой класс)", SeatConflicts.CountConflicts(new[,] { { 0, 0 }, { 0, 0 } }), 0);
        Check("CountConflicts(1 2 / 2 3 / 3 1)", SeatConflicts.CountConflicts(new[,] { { 1, 2 }, { 2, 3 }, { 3, 1 } }), 0);

        Check("Conflicts(1 1 / 1 0)", string.Join("; ", SeatConflicts.Conflicts(new[,] { { 1, 1 }, { 1, 0 } })),
            "команда 1: ряд 1 место 1 и ряд 1 место 2; команда 1: ряд 1 место 1 и ряд 2 место 1");
        Check("Conflicts(1 2 / 2 1)", string.Join("; ", SeatConflicts.Conflicts(new[,] { { 1, 2 }, { 2, 1 } })), "");
        Check("Conflicts(класс), сколько строк", SeatConflicts.Conflicts(seats).Length, 5);

        Check("Arrange(3, 3, 2)", ToText(ExamSeating.Arrange(3, 3, 2)), "1 0 1 / 0 2 0 / 2 0 0");
        Check("Arrange(2, 4, 5), мест не хватило", ToText(ExamSeating.Arrange(2, 4, 5)), "1 0 1 0 / 0 2 0 2");
        Check("Arrange(4, 3, 1)", ToText(ExamSeating.Arrange(4, 3, 1)), "1 0 1 / 0 0 0 / 0 0 0 / 0 0 0");
    }

    // Массив одной строкой для проверок: ряды через " / ".
    static string ToText(int[,] seats)
    {
        string text = "";
        for (int r = 0; r < seats.GetLength(0); r++)
        {
            if (r > 0) text += " / ";
            for (int c = 0; c < seats.GetLength(1); c++)
                text += (c > 0 ? " " : "") + seats[r, c];
        }
        return text;
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
