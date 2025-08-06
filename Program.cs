using UnniversitySystem_EF_Core.Helper;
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
            //to create system menu ...
            bool exit = true;
            do
            {
                char choice;
                Console.Clear();
                Console.WriteLine("Welcome to University System");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. View Student By ID");
                Console.WriteLine("4. Update Student Name");
                Console.WriteLine("5. Update Student Marks");
                Console.WriteLine("6. Update Student Email");
                Console.WriteLine("7. Delete Student");
                Console.WriteLine("0. Exit");
                //to get user choice ...
                choice = Validation.CharValidation("your choice");



            } while (exit);
        }
    }
}
