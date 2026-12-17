using System.Collections.ObjectModel;
using Novak_Lr5_BAI_24_01.Models;

namespace Novak_Lr5_BAI_24_01.Services
{
    public interface IStudentService
    {
        ObservableCollection<Student> Students { get; }

        Student[] GetAll();
        Student? GetById(int id);
        void Add(Student student);
        bool Update(Student student);
        void Delete(int id);
    }
}