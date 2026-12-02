using System.Data.Common;

namespace LibraryBook
{
    class Book
    {
        private int _id;
        private string _title = string.Empty;
        private string _author = string.Empty;
        private string _genre = string.Empty;
        public bool IsAvailable {get; private set;}

        internal void MarkAsBorrowed() // internal - shu assembly ichida ushbu methodga call qilsak bo'ladi.
        {
            IsAvailable = false;
        }
        internal void MarkAsReturned()
        {
           IsAvailable = true; 
        }
        public Book(int id, string title, string author, string genre, bool isAvailable)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            IsAvailable = isAvailable;
        }

        public int Id
        {
            get => _id;
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("Book ID cannot be negative!");
                }
                _id = value;
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Book title cannot be empty!");
                }
                _title = value.Trim();
            }
        }

        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Book author cannot be empty!");
                }
                _author = value.Trim();
            }
        }
        public string Genre
        {
            get => _genre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Book genre cannot be empty!");
                }
                _genre = value.Trim();
            }
        }


        public void DisplayBookInfo()
        {
            Console.WriteLine("====== Book Info ========");
            Console.WriteLine($"Book ID: {Id}");
            Console.WriteLine($"Book Title: {Title}");
            Console.WriteLine($"Book Author: {Author}");
            Console.WriteLine($"Book Genre: {Genre}");
            Console.WriteLine($"Is available: {(IsAvailable? "Yes": "No")}");
            Console.WriteLine("─────────────────────────\n");


        }

    }
}