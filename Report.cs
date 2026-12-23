// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        int[,] seats = ClassRoom.Seats;

        Console.WriteLine("Напарники рядом:");
        foreach (string line in SeatConflicts.Conflicts(seats))
            Console.WriteLine(line);

        Console.WriteLine();
        Console.WriteLine("Рассадка на контрольную, 10 команд:");
        int[,] exam = ExamSeating.Arrange(5, 8, 10);
        for (int r = 0; r < exam.GetLength(0); r++)
        {
            string line = $"ряд {r + 1}:";
            for (int c = 0; c < exam.GetLength(1); c++)
                line += exam[r, c] == 0 ? "  ." : $"{exam[r, c],3}";
            Console.WriteLine(line);
        }
        Console.WriteLine($"Напарников рядом: {SeatConflicts.CountConflicts(exam)}");
    }
}
