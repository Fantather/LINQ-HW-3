using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 2
// Создайте пользовательский тип "Журнал". Необходимо хранить такую инфор­мацию:

// Название Журнала;
// Жанр;
// Количество страниц в выпуске;
// Дата выпуска.
// Для массива журналов выполните следующие задания:

// Проверьте у всех ли журналов количество страниц больше 30. Используйте метод All.
// Проверьте у всех ли журналов жанр Политика, Мода или Спорт. Используйте метод All.
// Проверьте есть ли хотя бы один журнал в жанре Сад и Огород. Используйте метод Any.
// Проверьте есть ли в массиве хотя бы один журнал в жанре Рыбалка. Используйте метод Any.
// Проверьте есть ли в массиве журналы по Охоте. Используйте метод Contains. Обратите внимание, что Охота может быть написана в любом регистре. Вам необходимо игнорировать регистр.
// Отобразите первый журнал с годом выпуска 2022. Используйте метод FirstOrDefault.
// Отобразите последний журнал название, которого начинается с Авто. Используйте метод LastOrDefault

namespace LINQ_HW_3.Task_2
{
    internal class Magazine
    {
        public string Title { get; set; }
        public Genre Genres { get; set; }
        public int PageCount { get; set; }
        public DateTime ReleaseDate { get; set; }


        public Magazine(string title, Genre genre, int pageCount, DateTime releaseDate)
        {
            Title = title;
            Genres = genre;
            PageCount = pageCount;
            ReleaseDate = releaseDate;
        }
    }
}
