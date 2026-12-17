using System.Collections.ObjectModel;
using Novak_Lr5_BAI_24_01.Models;

namespace Novak_Lr5_BAI_24_01.Services
{
    public interface IBookService
    {
        ObservableCollection<Book> Books { get; }

        Book[] GetAll();
        Book? GetById(int id);
        void Add(Book book);
        bool Update(Book book);
        void Delete(int id);
    }
}