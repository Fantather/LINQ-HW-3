using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 1
// Для массива фамилий выполните следующие задания:

// Проверьте все ли фамилии имеют длину больше трёх символов. Используйте метод All.
// Проверьте все ли фамилии имеют длину больше трёх символов и меньше десяти символов. Используйте метод All.
// Проверьте есть ли в массиве хотя бы одна фамилия, которая начинается с W. Используйте метод Any.
// Проверьте есть ли в массиве хотя бы одна фамилия, которая заканчивается на Y. Используйте метод Any.
// Проверьте есть ли в массиве фамилия Orange. Используйте метод Contains.
// Отобразите первую фамилию с длиной равной 6. Используйте метод First­Or­Default.
// Отобразите последнюю фамилию с длиной меньше 15. Используйте метод LastOrDefault.

namespace LINQ_HW_3.Task_1
{
    internal static class Task1
    {
        // Проверьте все ли фамилии имеют длину больше трёх символов. Используйте метод All.
        public static bool AllSurnamesLongerThanThree(string[] surnames)
        {
            return surnames.All(s => s.Length > 3);
        }

        // Проверьте все ли фамилии имеют длину больше трёх символов и меньше десяти символов. Используйте метод All.
        public static bool AllSurnamesLengthBetweenThreeAndTen(string[] surnames)
        {
            return surnames.All(s => s.Length > 3 && s.Length < 10);
        }

        // Проверьте есть ли в массиве хотя бы одна фамилия, которая начинается с W. Используйте метод Any.
        public static bool AnySurnameStartsWithW(string[] surnames)
        {
            return surnames.Any(s => s.StartsWith('W'));
        }

        // Проверьте есть ли в массиве хотя бы одна фамилия, которая заканчивается на Y. Используйте метод Any.
        public static bool AnySurnameEndsWithY(string[] surnames)
        {
            return surnames.Any(s => s.EndsWith("Y", StringComparison.OrdinalIgnoreCase));
        }

        // Проверьте есть ли в массиве фамилия Orange. Используйте метод Contains.
        public static bool ContainsSurnameOrange(string[] surnames)
        {
            return surnames.Contains("Orange");
        }

        // Отобразите первую фамилию с длиной равной 6. Используйте метод First­Or­Default.
        public static string? FirstSurnameLengthSix(string[] surnames)
        {
            return surnames.FirstOrDefault(s => s.Length == 6);
        }

        // Отобразите последнюю фамилию с длиной меньше 15. Используйте метод LastOrDefault.
        public static string? LastSurnameLengthLessThanFifteen(string[] surnames)
        {
            return surnames.LastOrDefault(s => s.Length < 15);
        }
    }
}
