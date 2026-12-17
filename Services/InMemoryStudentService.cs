using System.Collections.ObjectModel;
using System.Linq;
using Novak_Lr5_BAI_24_01.Models;

namespace Novak_Lr5_BAI_24_01.Services
{
    public class InMemoryStudentService : IStudentService
    {
        private readonly object _lock = new();
        private int _nextId = 4;

        public ObservableCollection<Student> Students { get; } = new()
        {
            new Student
            {
                Id = 1,
                FullName = "Смирнова Анна Игоревна",
                Group = "БАИ-24-01",
                Course = 2,
                AverageGrade = 4.7m
            },
            new Student
            {
                Id = 2,
                FullName = "Иванов Максим Олегович",
                Group = "БАИ-24-01",
                Course = 2,
                AverageGrade = 4.2m
            },
            new Student
            {
                Id = 3,
                FullName = "Волкова Мария Денисовна",
                Group = "БАИ-25-02",
                Course = 1,
                AverageGrade = 4.9m
            }
        };

        public Student[] GetAll()
        {
            lock (_lock)
            {
                return Students.ToArray();
            }
        }

        public Student? GetById(int id)
        {
            lock (_lock)
            {
                return Students.FirstOrDefault(student => student.Id == id);
            }
        }

        public void Add(Student student)
        {
            lock (_lock)
            {
                student.Id = _nextId++;
                Students.Add(student);
            }
        }

        public bool Update(Student student)
        {
            lock (_lock)
            {
                var current = Students.FirstOrDefault(item => item.Id == student.Id);

                if (current is null)
                    return false;

                Students[Students.IndexOf(current)] = student;
                return true;
            }
        }

        public void Delete(int id)
        {
            lock (_lock)
            {
                var student = Students.FirstOrDefault(item => item.Id == id);

                if (student is not null)
                    Students.Remove(student);
            }
        }
    }
}