
using System;
using System.Collections.Generic;

// 1️⃣ التجريد Abstraction
interface ILibraryItem
{
    void DisplayInfo();
}

// 2️⃣ فئة مجردة Abstract Class
abstract class LibraryItem : ILibraryItem
{
    public string Title { get; set; }
    public string Author { get; set; }

    public abstract void DisplayInfo();
}

// 3️⃣ الوراثة وتعدد الأشكال Inheritance & Polymorphism
class Book : LibraryItem
{
    public int Pages { get; set; }

    public override void DisplayInfo()
    {
        // ✅ تم إضافة $
        Console.WriteLine(" Book: {Title} by {Author}, {Pages} pages");
    }
}

class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }

    public override void DisplayInfo()
    {
        // ✅ تم إضافة $
        Console.WriteLine(" Magazine: {Title} (Issue {IssueNumber})");
    }
}

// 4️⃣ التغليف Encapsulation
class Library
{
    private List<LibraryItem> items = new List<LibraryItem>();

    // خاصية للتحكم بالوصول إلى العناصر
    public List<LibraryItem> Items
    {
        get { return items; }
    }

    public void AddItem(LibraryItem item)
    {
        items.Add(item);
    }

    public void ShowAllItems()
    {
        foreach (var item in items)
            item.DisplayInfo();
    }
}

// 5️⃣ التفويضات والأحداث Delegates & Events
delegate void LibraryEventHandler(string message);

class LibraryNotifier
{
    public event LibraryEventHandler OnItemAdded;

    public void Notify(string message)
    {
        // ✅ تم تصحيح استدعاء الحدث (Invoke)
        if (OnItemAdded != null)
        {
            OnItemAdded.Invoke(message);
        }
    }
}

// 6️⃣ الفئات والإجراءات الثابتة Static Classes & Members
static class LibraryUtils
{
    public static void PrintWelcome()
    {
        Console.WriteLine(" Welcome to the Library Management System!\n");
    }

    public static int TotalItems(Library library)
    {
        return library.Items.Count;
    }
}

// ✅ البرنامج الرئيسي
class Program
{
    static void Main()
    {
        LibraryUtils.PrintWelcome();

        Library library = new Library();
        LibraryNotifier notifier = new LibraryNotifier();

        // ✅ تم إضافة $
        notifier.OnItemAdded += msg => Console.WriteLine(" Notification: {msg}");

        // إضافة عناصر
        var book = new Book { Title = "C# Fundamentals", Author = "John Doe", Pages = 350 };
        var mag = new Magazine { Title = "Tech Monthly", Author = "Various", IssueNumber = 58 };

        library.AddItem(book);
        // ✅ تم إضافة $
        notifier.Notify("New book added: {book.Title}");

        library.AddItem(mag);
        // ✅ تم إضافة $
        notifier.Notify("New magazine added: {mag.Title}");

        // عرض العناصر
        Console.WriteLine("\n All Library Items:");
        library.ShowAllItems();

        // ✅ تم إضافة $
        Console.WriteLine("\n Total Items: {LibraryUtils.TotalItems(library)}");
    }
}

