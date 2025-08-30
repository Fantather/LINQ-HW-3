using System;
using LINQ_HW_3.Task_1;
using LINQ_HW_3.Task_2;

class Program
{
    static void Main()
    {
        string[] surnames = new string[]
        {
            "Smith",      // длина 5
            "Johnson",    // длина 7
            "Williams",   // длина 8
            "Brown",      // длина 5
            "Taylor",     // длина 6 (подходит для FirstOrDefault длина = 6)
            "Walker",     // начинается с W
            "Kennedy",    // заканчивается на Y
            "Orange",     // проверка Contains
            "Anderson",   // длина 8
            "Alexandrov"  // длина 10 (близко к границе проверки < 10)
        };

        Magazine[] magazines = new Magazine[]
        {
            new Magazine("World Politics", Genre.Politics, 45, new DateTime(2021, 5, 10)),
            new Magazine("Fashion Star", Genre.Fashion, 60, new DateTime(2020, 11, 2)),
            new Magazine("Sports Life", Genre.Sport, 55, new DateTime(2019, 7, 14)),
            new Magazine("Garden Secrets", Genre.Garden, 40, new DateTime(2023, 4, 1)),
            new Magazine("Fishing Pro", Genre.Fishing, 38, new DateTime(2022, 8, 20)),
            new Magazine("Hunting World", Genre.Hunting, 70, new DateTime(2022, 12, 5)),
            new Magazine("AutoExpert", Genre.Car, 90, new DateTime(2023, 1, 10))
        };

        Console.WriteLine("=== Задание 1: Работа с фамилиями ===");
        Console.WriteLine($"Все фамилии длиннее 3 символов: {Task1.AllSurnamesLongerThanThree(surnames)}");
        Console.WriteLine($"Все фамилии длиной от 4 до 9 символов: {Task1.AllSurnamesLengthBetweenThreeAndTen(surnames)}");
        Console.WriteLine($"Есть фамилия, начинающаяся с W: {Task1.AnySurnameStartsWithW(surnames)}");
        Console.WriteLine($"Есть фамилия, заканчивающаяся на Y: {Task1.AnySurnameEndsWithY(surnames)}");
        Console.WriteLine($"Содержит фамилию Orange: {Task1.ContainsSurnameOrange(surnames)}");
        Console.WriteLine($"Первая фамилия длиной 6: {Task1.FirstSurnameLengthSix(surnames)}");
        Console.WriteLine($"Последняя фамилия длиной < 15: {Task1.LastSurnameLengthLessThanFifteen(surnames)}");

        Console.WriteLine("\n=== Задание 2: Работа с журналами ===");
        Console.WriteLine($"Все журналы имеют больше 30 страниц: {magazines.AllMagazinesHaveMoreThan30Pages()}");
        Console.WriteLine($"Все журналы жанра Политика/Мода/Спорт: {magazines.AllMagazinesHaveGenrePoliticsFashionOrSports()}");
        Console.WriteLine($"Есть журнал про сад и огород: {magazines.AnyMagazineWithGardenGenre()}");
        Console.WriteLine($"Есть журнал про рыбалку: {magazines.AnyMagazineWithFishingGenre()}");
        Console.WriteLine($"Есть журнал про охоту: {magazines.ContainsMagazineWithHuntingGenre()}");

        var first2022 = magazines.FirstMagazineReleasedIn2022();
        Console.WriteLine($"Первый журнал с годом выпуска 2022: {(first2022 != null ? first2022.Title : "не найден")}");

        var lastAuto = magazines.LastMagazineStartsWithAuto();
        Console.WriteLine($"Последний журнал, начинающийся с 'Auto': {(lastAuto != null ? lastAuto.Title : "не найден")}");
    }
}
