namespace LINQ3_D.Z_10._07._25
{
    class Program
    {

        class Journal
        {
            public string Title { get; set; }
            public string Genre { get; set; }
            public int PagesCount { get; set; }
            public DateTime ReleaseDate { get; set; }
        }
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Массив фамилий для обработки
            string[] surnames = {
            "Smith", "Johnson", "Williams", "Brown",
            "White", "Wright", "Murray", "Taylor", "Clark"
        };

            Console.WriteLine("=== ЗАДАНИЕ 1 ===");

            // 1. Все ли фамилии длиной больше 3 символов?
            bool allLongerThanThree = surnames.All(s => s.Length > 3);
            Console.WriteLine("1. Все фамилии длиной больше 3 символов: " + allLongerThanThree);

            // 2. Все ли фамилии длиной больше 3 и меньше 10 символов?
            bool allLengthBetween3And10 = surnames.All(s => s.Length > 3 && s.Length < 10);
            Console.WriteLine("2. Все фамилии длиной от 4 до 9 символов: " + allLengthBetween3And10);

            // 3. Есть ли фамилия, начинающаяся с 'W'?
            bool anyStartsWithW = surnames.Any(s => s.StartsWith("W"));
            Console.WriteLine("3. Есть фамилия, начинающаяся с 'W': " + anyStartsWithW);

            // 4. Есть ли фамилия, заканчивающаяся на 'Y'?
            bool anyEndsWithY = surnames.Any(s => s.EndsWith("Y"));
            Console.WriteLine("4. Есть фамилия, заканчивающаяся на 'Y': " + anyEndsWithY);

            // 5. Есть ли фамилия "Orange"?
            bool containsOrange = surnames.Contains("Orange");
            Console.WriteLine("5. Массив содержит фамилию 'Orange': " + containsOrange);

            // 6. Первая фамилия длиной 6 символов
            string firstWithLength6 = surnames.FirstOrDefault(s => s.Length == 6);
            Console.WriteLine("6. Первая фамилия длиной 6 символов: " +
                (firstWithLength6 ?? "не найдена"));

            // 7. Последняя фамилия длиной меньше 15 символов
            string lastLessThan15 = surnames.LastOrDefault(s => s.Length < 15);
            Console.WriteLine("7. Последняя фамилия длиной меньше 15 символов: " +
                (lastLessThan15 ?? "не найдена"));


            Console.WriteLine("=== ЗАДАНИЕ 2 ===");


            Journal[] journals = new Journal[]
            {
            new Journal { Title = "Политика Сегодня", Genre = "Политика", PagesCount = 40, ReleaseDate = new DateTime(2022, 3, 15) },
            new Journal { Title = "Мода и стиль", Genre = "Мода", PagesCount = 50, ReleaseDate = new DateTime(2021, 11, 10) },
            new Journal { Title = "Спорт Эксперт", Genre = "Спорт", PagesCount = 35, ReleaseDate = new DateTime(2022, 1, 20) },
            new Journal { Title = "Сад и Огород", Genre = "Сад и Огород", PagesCount = 45, ReleaseDate = new DateTime(2020, 5, 5) },
            new Journal { Title = "Рыбалка на Волге", Genre = "Рыбалка", PagesCount = 30, ReleaseDate = new DateTime(2023, 2, 12) },
            new Journal { Title = "Охота и природа", Genre = "Охота", PagesCount = 55, ReleaseDate = new DateTime(2022, 7, 7) },
            new Journal { Title = "Автомобильный Мир", Genre = "Авто", PagesCount = 60, ReleaseDate = new DateTime(2021, 9, 1) },
            new Journal { Title = "Автоспорт Сегодня", Genre = "Авто", PagesCount = 42, ReleaseDate = new DateTime(2022, 12, 12) }
            };


            // 1. Все ли журналы имеют количество страниц > 30?
            bool allPagesMoreThan30 = journals.All(j => j.PagesCount > 30);
            Console.WriteLine("1. У всех журналов количество страниц больше 30: " + allPagesMoreThan30);

            // 2. Все ли журналы в жанрах: Политика, Мода или Спорт?
            string[] allowedGenres = { "Политика", "Мода", "Спорт" };
            bool allGenresAllowed = journals.All(j => allowedGenres.Contains(j.Genre));
            Console.WriteLine("2. У всех журналов жанр Политика, Мода или Спорт: " + allGenresAllowed);

            // 3. Есть ли хотя бы один журнал жанра "Сад и Огород"?
            bool anyGarden = journals.Any(j => j.Genre == "Сад и Огород");
            Console.WriteLine("3. Есть журнал в жанре 'Сад и Огород': " + anyGarden);

            // 4. Есть ли хотя бы один журнал жанра "Рыбалка"?
            bool anyFishing = journals.Any(j => j.Genre == "Рыбалка");
            Console.WriteLine("4. Есть журнал в жанре 'Рыбалка': " + anyFishing);

            // 5. Есть ли журнал в жанре "Охота" (игнорируя регистр)?
            bool containsHunting = journals.Any(j => j.Genre.Equals("охота", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("5. Есть журнал в жанре 'Охота' (без учёта регистра): " + containsHunting);

            // 6. Первый журнал с годом выпуска 2022
            Journal first2022 = journals.FirstOrDefault(j => j.ReleaseDate.Year == 2022);
            Console.WriteLine("6. Первый журнал с годом выпуска 2022: " + (first2022 != null ? first2022.Title : "не найден"));


        }
    }
}
