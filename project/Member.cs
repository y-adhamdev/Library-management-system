using LibraryBook;

namespace LibraryMember
{
    class Member
    {
        private int _id;
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        List<Book> _borrowedBooks = [];

        public Member(int id, string fullName, string email)
        {
            Id = id;
            FullName = fullName;
            Email = email;
        }
        public int Id
        {
            get => _id;
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("Book ID connot be negative!");
                }
                _id = value;
            }
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("FullName cannot be empty!");
                }
                _fullName = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Email cannot be empty");
                }

                _email = value.Trim();
            }
        }


        public void DisplayInfo()
        {
            Console.WriteLine("====== Member Info ======");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Fullname: {FullName}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Borrowed Books: {_borrowedBooks.Count}");
            Console.WriteLine("─────────────────────────\n");
        }

        public void BorrowBook(Book book)
        {
            
            Console.WriteLine("====== Borrowing Book ======");
            if (!book.IsAvailable)
            {
                Console.WriteLine("This book has already been borrowed!");
                Console.WriteLine("─────────────────────────\n");
                return;
            }
            _borrowedBooks.Add(book);
            book.MarkAsBorrowed();
            Console.WriteLine("Book successfully borrowed!");
            Console.WriteLine("─────────────────────────\n");

        }

        public void ReturnBook(int bookId)
        {
            Book? book = _borrowedBooks.Find(b => b.Id == bookId);
            Console.WriteLine("====== Returning Book ======");
            
            if(book == null)
            {
                Console.WriteLine("This book was not found in the member's list!\n");
                return;
            }
            _borrowedBooks.Remove(book);
            book.MarkAsReturned();
            Console.WriteLine("Book successfully returned!");
            Console.WriteLine("─────────────────────────\n");
            
        }

        public void DisplayBorrowedBooks()
        {
            if(_borrowedBooks.Count == 0)
            {
                Console.WriteLine("There aren't borrowed books.");
                return;
            }

            Console.WriteLine("====== Borrowed Books ======");

            for(int i = 0; i < _borrowedBooks.Count; i++)
            {
                Console.WriteLine($"{i+1}. {_borrowedBooks[i].Title}");
            }
            Console.WriteLine("─────────────────────────\n");

        }
    }
}