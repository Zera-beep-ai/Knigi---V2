using System;
using Microsoft.Data.Sqlite;

namespace BookAccountingApp
{
    class Program
    {
        
        private const string ConnectionString = "Data Source=books.db";

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("=== Учёт книг ===");
                Console.WriteLine("1. Показать все книги");
                Console.WriteLine("2. Добавить книгу");
                Console.WriteLine("3. Выйти из приложения");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllBooks();
                        break;
                    case "2":
                        AddBook();
                        break;
                    case "3":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Ошибка: введите 1, 2 или 3.");
                        break;
                }
            }
        }

        static void ShowAllBooks()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = "SELECT Id, Title, Author, Year FROM Books ORDER BY Id;";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("\n--- Список книг ---");
            if (!reader.HasRows)
            {
                Console.WriteLine("В базе данных пока нет ни одной книги.");
                return;
            }

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string title = reader.GetString(1);
                string author = reader.GetString(2);
                int year = reader.GetInt32(3);

                Console.WriteLine($"[{id}] «{title}» — {author} ({year} г.)");
            }
        }

        static void AddBook()
        {
            Console.WriteLine("\n--- Добавление новой книги ---");

            
            string title;
            while (true)
            {
                Console.Write("Введите название книги: ");
                title = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(title))
                    break;
                Console.WriteLine("Ошибка: название не может быть пустым.");
            }

           
            string author;
            while (true)
            {
                Console.Write("Введите автора: ");
                author = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(author))
                    break;
                Console.WriteLine("Ошибка: имя автора не может быть пустым.");
            }

           
            int year;
            while (true)
            {
                Console.Write("Введите год издания: ");
                if (int.TryParse(Console.ReadLine(), out year))
                    break;
                Console.WriteLine("Ошибка: год должен быть целым числом.");
            }

            
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = "INSERT INTO Books (Title, Author, Year) VALUES (@title, @author, @year);";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@author", author);
            command.Parameters.AddWithValue("@year", year);

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("Книга успешно добавлена в базу данных!");
            }
        }
    }
}
