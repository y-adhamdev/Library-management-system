using System;
using LibraryBook;
using LibraryMember;
class Program
{
    static void Main()
    {
        Book? book1 = null;
        Book? book2 = null;
        Book? book3 = null;
        Member? member1 = null;

        try
        {
            book1 = new(101, "Clean Code", "Robert C. Marti", "Technology", true);
            book2 = new(102, "Zero to One", "Peter Thiel", "Technology", true);
            book3 = new(103, "Atomic Habit", "James Clear", "Self-help", true);
            book1.DisplayBookInfo();
            book2.DisplayBookInfo();
            book3.DisplayBookInfo();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            member1 = new(101, "Forever Alone", "falone123@gmail.com");
            member1.DisplayInfo();
            member1.BorrowBook(book1!);
            member1.BorrowBook(book2!);
            member1.DisplayInfo();
            member1.BorrowBook(book2);

            member1.ReturnBook(101);
            member1.DisplayBorrowedBooks();


        }
        catch(ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        
        
    }
}