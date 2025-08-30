using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_HW_3.Task_2
{
    internal static class MagazineExtensions
    {
        // Проверьте у всех ли журналов количество страниц больше 30. Используйте метод All
        public static bool AllMagazinesHaveMoreThan30Pages(this IEnumerable<Magazine> magazines)
        {
            return magazines.All(m => m.PageCount > 30);
        }

        // Проверьте у всех ли журналов жанр Политика, Мода или Спорт. Используйте метод All
        public static bool AllMagazinesHaveGenrePoliticsFashionOrSports(this IEnumerable<Magazine> magazines)
        {
            return magazines.All(m => m.Genres == Genre.Politics || m.Genres == Genre.Fashion || m.Genres == Genre.Sport);
        }

        // Проверьте есть ли хотя бы один журнал в жанре Сад и Огород. Используйте метод Any
        public static bool AnyMagazineWithGardenGenre(this IEnumerable<Magazine> magazines)
        {
            return magazines.Any(m => m.Genres == Genre.Garden || m.Genres == Genre.KitchenGarden);
        }

        // Проверьте есть ли в массиве хотя бы один журнал в жанре Рыбалка. Используйте метод Any
        public static bool AnyMagazineWithFishingGenre(this IEnumerable<Magazine> magazines)
        {
            return magazines.Any(m => m.Genres == Genre.Fishing);
        }

        // Проверьте есть ли в массиве журналы по Охоте. Используйте метод Contains. Обратите внимание, что Охота может быть написана в любом регистре. Вам необходимо игнорировать регистр
        public static bool ContainsMagazineWithHuntingGenre(this IEnumerable<Magazine> magazines)
        {
            return magazines.Any(m => m.Genres == Genre.Hunting);

            // Предположим, что у меня не перечисление, а строка
            // return magazines.Any(m => m.Genres.Contains("Hunting", StringComparison.OrdinalIgnoreCase);
        }

        // Отобразите первый журнал с годом выпуска 2022. Используйте метод FirstOrDefault
        public static Magazine? FirstMagazineReleasedIn2022(this IEnumerable<Magazine> magazines)
        {
            return magazines.FirstOrDefault(m => m.ReleaseDate.Year == 2022);
        }

        // Отобразите последний журнал название, которого начинается с Авто. Используйте метод LastOrDefault
        public static Magazine? LastMagazineStartsWithAuto(this IEnumerable<Magazine> magazines)
        {
            return magazines.LastOrDefault(m => m.Title.StartsWith("Auto"));
        }
    }
}
