using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        ReadersDict = LoadReadersFromFile("readers.txt");
        BooksList = LoadBooksFromFile("books.txt");

        var (district, currentDate) = GetUserInput();

        FindAndPrintDebtorsInfo(district, currentDate);
    }
    private static Dictionary<int, string[]> ReadersDict = new Dictionary<int, string[]>();
    private static List<Book> BooksList = new List<Book>();
    public struct Book
    {
        public string Title;
        public string Author;
        public int Year;
        public int OwnerID;
        public string DateOfIssue;
    }
    private static void FindAndPrintDebtorsInfo(string district, string currentDate)
    {
        var readersInDistrict = FindReadersByDistrict(district);

        if (readersInDistrict.Count == 0)
        {
            Console.WriteLine("No readers found in this district.");
            return;
        }

        var debtors = FindDebtors(readersInDistrict, currentDate);

        if (debtors.Count == 0)
        {
            Console.WriteLine("No debtors found in this district.");
            return;
        }

        Console.WriteLine($"\nFound {debtors.Count} debtor(s) in district '{district}':");

        foreach (var debtor in debtors)
        {
            PrintDebtorsInfo(debtor.Key);
            PrintDebtorsBooks(debtor.Value);
        }
    }
    private static List<Book> LoadBooksFromFile(string filename)
    {
        var books = new List<Book>();
        var lines = File.ReadAllLines(filename);
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            var book = new Book
            {
                Title = parts[0].Trim(),
                Author = parts[1].Trim(),
                Year = int.Parse(parts[2].Trim()),
                OwnerID = int.Parse(parts[3].Trim()),
                DateOfIssue = parts[4].Trim()
            };
            books.Add(book);
        }
        return books;
    }
    private static Dictionary<int, string[]> LoadReadersFromFile(string filename)
    {
        var readers = new Dictionary<int, string[]>();
        var lines = File.ReadAllLines(filename);
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            var readerData = new string[6];
            readerData[0] = parts[1].Trim(); // ФИО
            readerData[1] = parts[2].Trim(); // Город
            readerData[2] = parts[3].Trim(); // Район
            readerData[3] = parts[4].Trim(); // Улица
            readerData[4] = parts[5].Trim(); // Дом
            readerData[5] = parts[6].Trim(); // Квартира

            readers[int.Parse(parts[0].Trim())] = readerData;
        }
        return readers;
    }
    private static (string district, string currentDate) GetUserInput()
    {
        Console.Write("Enter district:\n>>> ");
        string district = Console.ReadLine();

        Console.Write("Enter current date (DD.MM.YY):\n>>> ");
        string currentDate = Console.ReadLine();

        return (district, currentDate);
    }
    private static string GetReaderDistrict(int readerId)
    {
        return ReadersDict[readerId][2];
    }
    private static List<int> FindReadersByDistrict(string district)
    {
        var readersInDistrict = new List<int>();
        foreach (var reader in ReadersDict)
        {
            if (GetReaderDistrict(reader.Key).Equals(district, StringComparison.OrdinalIgnoreCase))
            {
                readersInDistrict.Add(reader.Key);
            }
        }
        return readersInDistrict;
    }
    private static bool IsBookBorrowed(Book book)
    {
        return book.OwnerID != 0;
    }
    private static string GetBookIssueDate(Book book)
    {
        return book.DateOfIssue;
    }
    private static int CalculateDaysBetween(string date1, string date2)
    {
        DateTime d1 = DateTime.ParseExact(date1, "dd.MM.yy", CultureInfo.InvariantCulture);
        DateTime d2 = DateTime.ParseExact(date2, "dd.MM.yy", CultureInfo.InvariantCulture);
        return (int)(d2 - d1).TotalDays;
    }
    private static bool IsDebtor(Book book, string currentDate)
    {
        if (!IsBookBorrowed(book)) return false;

        string issueDate = GetBookIssueDate(book);
        int days = CalculateDaysBetween(issueDate, currentDate);
        return days > 14;
    }
    private static List<Book> FindBooksByReaderID(int readerID)
    {
        return BooksList.Where(book => book.OwnerID == readerID).ToList();
    }
    private static Dictionary<int, List<Book>> FindDebtors(List<int> readerIDs, string currentDate)
    {
        var debtors = new Dictionary<int, List<Book>>();

        foreach (var readerID in readerIDs)
        {
            var readerBooks = FindBooksByReaderID(readerID);
            var overdueBooks = readerBooks.Where(book => IsDebtor(book, currentDate)).ToList();

            if (overdueBooks.Count > 0)
            {
                debtors[readerID] = overdueBooks;
            }
        }

        return debtors;
    }
    private static void PrintDebtorsInfo(int readerID)
    {
        var readerData = ReadersDict[readerID];
        Console.WriteLine($"Name: {readerData[0]}");
        Console.WriteLine($"Address: {readerData[1]}, {readerData[2]}, {readerData[3]}, {readerData[4]}, {readerData[5]}");
    }
    private static void PrintDebtorsBooks(List<Book> books)
    {
        Console.WriteLine("Overdue books:");
        foreach (var book in books)
        {
            Console.WriteLine($"  - {book.Author}: \"{book.Title}\"");
        }
    }
}