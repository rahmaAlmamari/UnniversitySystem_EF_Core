using UnniversitySystem_EF_Core.Repositories;
using UnniversitySystem_EF_Core.Services;

namespace UnniversitySystem_EF_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //to create a new instance of UniversityDbContext ...
            using UniversityDbContext context = new UniversityDbContext();
            //to ensure the database is created ...
            context.Database.EnsureCreated();
            //to create a new instance of StudentRepostriy and injecte it with context ...  
            IStudentRepostriy studentRepository = new StudentRepostriy(context);
            //to create a new instance of StudentService and injecte it with studentRepository ...
            IStudentService studentService = new StudentService(studentRepository);
        }
    }
}
