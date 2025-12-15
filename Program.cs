using Games.Data;
using Games.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Games.ConsoleApp
{
    internal class Program
    {
        private static GamesDbContext GetContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<GamesDbContext>();
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=GamesDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new GamesDbContext(optionsBuilder.Options);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var context = GetContext();
            context.Database.Migrate();

            SeedDataIfEmpty(context);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== Система учёта игр ===");
                Console.WriteLine("1. Поиск по названию игры");
                Console.WriteLine("2. Поиск по студии");
                Console.WriteLine("3. Поиск по названию игры и студии");
                Console.WriteLine("4. Поиск по жанру");
                Console.WriteLine("5. Поиск по году релиза");
                Console.WriteLine("6. Все однопользовательские игры");
                Console.WriteLine("7. Все многопользовательские игры");
                Console.WriteLine("8. Игра с максимальным количеством продаж");
                Console.WriteLine("9. Игра с минимальным количеством продаж");
                Console.WriteLine("10. Топ-3 самых продаваемых игр");
                Console.WriteLine("11. Топ-3 самых непродаваемых игр");
                Console.WriteLine("12. Добавить новую игру");
                Console.WriteLine("13. Изменить существующую игру");
                Console.WriteLine("14. Удалить игру");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": SearchByTitle(context); break;
                    case "2": SearchByStudio(context); break;
                    case "3": SearchByTitleAndStudio(context); break;
                    case "4": SearchByGenre(context); break;
                    case "5": SearchByYear(context); break;
                    case "6": ShowSinglePlayerGames(context); break;
                    case "7": ShowMultiPlayerGames(context); break;
                    case "8": ShowMaxSoldGame(context); break;
                    case "9": ShowMinSoldGame(context); break;
                    case "10": ShowTop3BestSelling(context); break;
                    case "11": ShowTop3LeastSelling(context); break;
                    case "12": AddNewGame(context); break;
                    case "13": EditGame(context); break;
                    case "14": DeleteGame(context); break;
                    case "0": running = false; Console.WriteLine("До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
            }
        }

        private static void SeedDataIfEmpty(GamesDbContext context)
        {
            if (context.Games.Any()) return;

            var games = new List<Game>
            {
                new Game { Title = "The Witcher 3: Wild Hunt", Studio = "CD Projekt RED", Genre = "RPG", ReleaseDate = new DateTime(2015, 5, 19), Mode = GameMode.SinglePlayer, CopiesSold = 50000000 },
                new Game { Title = "Cyberpunk 2077", Studio = "CD Projekt RED", Genre = "RPG", ReleaseDate = new DateTime(2020, 12, 10), Mode = GameMode.SinglePlayer, CopiesSold = 25000000 },
                new Game { Title = "Counter-Strike 2", Studio = "Valve", Genre = "Шутер", ReleaseDate = new DateTime(2023, 9, 27), Mode = GameMode.MultiPlayer, CopiesSold = 40000000 },
                new Game { Title = "GTA V", Studio = "Rockstar North", Genre = "Action", ReleaseDate = new DateTime(2013, 9, 17), Mode = GameMode.Both, CopiesSold = 200000000 },
                new Game { Title = "Minecraft", Studio = "Mojang", Genre = "Sandbox", ReleaseDate = new DateTime(2011, 11, 18), Mode = GameMode.Both, CopiesSold = 300000000 },
                new Game { Title = "Tetris", Studio = "Various", Genre = "Puzzle", ReleaseDate = new DateTime(1984, 6, 6), Mode = GameMode.SinglePlayer, CopiesSold = 520000000 }
            };

            context.Games.AddRange(games);
            context.SaveChanges();
            Console.WriteLine("Тестовые данные добавлены.");
        }

        private static void PrintGames(IEnumerable<Game> games)
        {
            if (!games.Any())
            {
                Console.WriteLine("Игры не найдены.");
                return;
            }

            foreach (var game in games)
            {
                Console.WriteLine($"\nID: {game.Id}");
                Console.WriteLine($"Название: {game.Title}");
                Console.WriteLine($"Студия: {game.Studio}");
                Console.WriteLine($"Жанр: {game.Genre}");
                Console.WriteLine($"Релиз: {game.ReleaseDate:dd.MM.yyyy}");
                Console.WriteLine($"Режим: {GetModeName(game.Mode)}");
                Console.WriteLine($"Продано копий: {game.CopiesSold:N0}");
                Console.WriteLine("―".PadRight(40, '―'));
            }
        }

        private static string GetModeName(GameMode mode) => mode switch
        {
            GameMode.SinglePlayer => "Однопользовательский",
            GameMode.MultiPlayer => "Многопользовательский",
            GameMode.Both => "Оба режима",
            _ => "Неизвестно"
        };

        //Задание 1
        static void SearchByTitle(GamesDbContext context)
        {
            Console.Write("Введите название игры (или часть): ");
            string? search = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(search)) return;

            var results = context.Games
                .Where(g => g.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(g => g.Title)
                .ToList();

            Console.WriteLine($"\nРезультаты поиска по названию \"{search}\":");
            PrintGames(results);
        }

        static void SearchByStudio(GamesDbContext context)
        {
            Console.Write("Введите название студии (или часть): ");
            string? search = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(search)) return;

            var results = context.Games
                .Where(g => g.Studio.Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(g => g.Studio)
                .ToList();

            Console.WriteLine($"\nИгры студии содержащей \"{search}\":");
            PrintGames(results);
        }

        static void SearchByTitleAndStudio(GamesDbContext context)
        {
            Console.Write("Введите название игры: ");
            string? title = Console.ReadLine()?.Trim();
            Console.Write("Введите студию: ");
            string? studio = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(studio)) return;

            var results = context.Games
                .Where(g => g.Title.Contains(title, StringComparison.OrdinalIgnoreCase) &&
                            g.Studio.Contains(studio, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"\nРезультаты поиска \"{title}\" от \"{studio}\":");
            PrintGames(results);
        }

        static void SearchByGenre(GamesDbContext context)
        {
            Console.Write("Введите жанр: ");
            string? genre = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(genre)) return;

            var results = context.Games
                .Where(g => g.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"\nИгры жанра \"{genre}\":");
            PrintGames(results);
        }

        static void SearchByYear(GamesDbContext context)
        {
            Console.Write("Введите год релиза: ");
            if (!int.TryParse(Console.ReadLine(), out int year) || year < 1900 || year > DateTime.Now.Year)
            {
                Console.WriteLine("Некорректный год.");
                return;
            }

            var results = context.Games
                .Where(g => g.ReleaseDate.Year == year)
                .ToList();

            Console.WriteLine($"\nИгры {year} года:");
            PrintGames(results);
        }

        //Задание 2
        static void ShowSinglePlayerGames(GamesDbContext context)
        {
            var results = context.Games
                .Where(g => g.Mode == GameMode.SinglePlayer || g.Mode == GameMode.Both)
                .OrderByDescending(g => g.CopiesSold)
                .ToList();

            Console.WriteLine("\nОднопользовательские игры (включая с поддержкой мультиплеера):");
            PrintGames(results);
        }

        static void ShowMultiPlayerGames(GamesDbContext context)
        {
            var results = context.Games
                .Where(g => g.Mode == GameMode.MultiPlayer || g.Mode == GameMode.Both)
                .OrderByDescending(g => g.CopiesSold)
                .ToList();

            Console.WriteLine("\nМногопользовательские игры (включая с поддержкой одиночной):");
            PrintGames(results);
        }

        static void ShowMaxSoldGame(GamesDbContext context)
        {
            var game = context.Games.OrderByDescending(g => g.CopiesSold).FirstOrDefault();
            if (game == null) { Console.WriteLine("Нет данных."); return; }

            Console.WriteLine("\nИгра с максимальным количеством продаж:");
            PrintGames(new[] { game });
        }

        static void ShowMinSoldGame(GamesDbContext context)
        {
            var game = context.Games.OrderBy(g => g.CopiesSold).FirstOrDefault();
            if (game == null) { Console.WriteLine("Нет данных."); return; }

            Console.WriteLine("\nИгра с минимальным количеством продаж:");
            PrintGames(new[] { game });
        }

        static void ShowTop3BestSelling(GamesDbContext context)
        {
            var results = context.Games
                .OrderByDescending(g => g.CopiesSold)
                .Take(3)
                .ToList();

            Console.WriteLine("\nТоп-3 самых продаваемых игр:");
            PrintGames(results);
        }

        static void ShowTop3LeastSelling(GamesDbContext context)
        {
            var results = context.Games
                .OrderBy(g => g.CopiesSold)
                .Take(3)
                .ToList();

            Console.WriteLine("\nТоп-3 самых непродаваемых игр:");
            PrintGames(results);
        }

        //Задание 3
        static void AddNewGame(GamesDbContext context)
        {
            Console.Write("Название игры: ");
            string? title = Console.ReadLine()?.Trim();
            Console.Write("Студия: ");
            string? studio = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(studio))
            {
                Console.WriteLine("Название и студия обязательны.");
                return;
            }

            bool exists = context.Games
                .Any(g => g.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
                          g.Studio.Equals(studio, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                Console.WriteLine("Игра с таким названием и студией уже существует!");
                return;
            }

            var game = new Game
            {
                Title = title,
                Studio = studio
            };

            Console.Write("Жанр: ");
            game.Genre = Console.ReadLine()?.Trim() ?? "Не указан";

            Console.Write("Год релиза: ");
            if (int.TryParse(Console.ReadLine(), out int year))
                game.ReleaseDate = new DateTime(year, 1, 1);

            Console.Write("Режим (1 - Single, 2 - Multi, 3 - Both): ");
            if (Enum.TryParse(Console.ReadLine(), out GameMode mode))
                game.Mode = mode;

            Console.Write("Проданные копии (число): ");
            if (long.TryParse(Console.ReadLine(), out long copies))
                game.CopiesSold = copies;

            context.Games.Add(game);
            context.SaveChanges();

            Console.WriteLine("Игра успешно добавлена!");
        }

        static void EditGame(GamesDbContext context)
        {
            Console.Write("Введите ID игры для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ID.");
                return;
            }

            var game = context.Games.FirstOrDefault(g => g.Id == id);
            if (game == null)
            {
                Console.WriteLine("Игра не найдена.");
                return;
            }

            Console.WriteLine($"\nТекущие данные игры (ID {id}):");
            PrintGames(new[] { game });

            Console.WriteLine("\nВведите новые значения (оставьте пустым для сохранения текущего):");

            Console.Write($"Название [{game.Title}]: ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) game.Title = input.Trim();

            Console.Write($"Студия [{game.Studio}]: ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) game.Studio = input.Trim();

            Console.Write($"Жанр [{game.Genre}]: ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) game.Genre = input.Trim();

            Console.Write($"Год релиза [{game.ReleaseDate.Year}]: ");
            input = Console.ReadLine();
            if (int.TryParse(input, out int year)) game.ReleaseDate = new DateTime(year, game.ReleaseDate.Month, game.ReleaseDate.Day);

            Console.Write($"Режим (1-Single,2-Multi,3-Both) [{game.Mode}]: ");
            input = Console.ReadLine();
            if (Enum.TryParse(input, out GameMode mode)) game.Mode = mode;

            Console.Write($"Продано копий [{game.CopiesSold}]: ");
            input = Console.ReadLine();
            if (long.TryParse(input, out long copies)) game.CopiesSold = copies;

            context.SaveChanges();
            Console.WriteLine("Игра успешно обновлена!");
        }

        static void DeleteGame(GamesDbContext context)
        {
            Console.Write("Название игры для удаления: ");
            string? title = Console.ReadLine()?.Trim();
            Console.Write("Студия: ");
            string? studio = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(studio)) return;

            var game = context.Games
                .FirstOrDefault(g => g.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
                                    g.Studio.Equals(studio, StringComparison.OrdinalIgnoreCase));

            if (game == null)
            {
                Console.WriteLine("Игра не найдена.");
                return;
            }

            Console.WriteLine($"\nНайдена игра для удаления:");
            PrintGames(new[] { game });

            Console.Write("\nВы уверены, что хотите удалить эту игру? (да/нет): ");
            string? confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "да" || confirm == "yes" || confirm == "y")
            {
                context.Games.Remove(game);
                context.SaveChanges();
                Console.WriteLine("Игра успешно удалена.");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
        }
    }
}