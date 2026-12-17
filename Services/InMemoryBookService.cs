using System.Collections.ObjectModel;
using System.Linq;
using Novak_Lr5_BAI_24_01.Models;

namespace Novak_Lr5_BAI_24_01.Services
{
    public class InMemoryBookService : IBookService
    {
        private readonly object _lock = new();
        private int _nextId = 4;

        public ObservableCollection<Book> Books { get; } = new()
        {
            new Book
            {
                Id = 1,
                Title = "Чистый код",
                Author = "Роберт Мартин",
                Year = 2008,
                Genre = "Программирование"
            },
            new Book
            {
                Id = 2,
                Title = "CLR via C#",
                Author = "Джеффри Рихтер",
                Year = 2012,
                Genre = "Программирование"
            },
            new Book
            {
                Id = 3,
                Title = "1984",
                Author = "Джордж Оруэлл",
                Year = 1949,
                Genre = "Антиутопия"
            }
        };

        public Book[] GetAll()
        {
            lock (_lock)
            {
                return Books.ToArray();
            }
        }

        public Book? GetById(int id)
        {
            lock (_lock)
            {
                return Books.FirstOrDefault(book => book.Id == id);
            }
        }

        public void Add(Book book)
        {
            lock (_lock)
            {
                book.Id = _nextId++;
                Books.Add(book);
            }
        }

        public bool Update(Book book)
        {
            lock (_lock)
            {
                var current = Books.FirstOrDefault(item => item.Id == book.Id);

                if (current is null)
                    return false;

                int index = Books.IndexOf(current);
                Books[index] = book;
                return true;
            }
        }

        public void Delete(int id)
        {
            lock (_lock)
            {
                var book = Books.FirstOrDefault(item => item.Id == id);

                if (book is not null)
                    Books.Remove(book);
            }
        }
    }
}