using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnniversitySystem_EF_Core.Repositories;

namespace UnniversitySystem_EF_Core.Services
{
    public class StudentService
    {
        //to create private field for the StudentRepostriy ...
        private readonly IStudentRepostriy _studentRepository;
        //to create StudentService constructor ...
        public StudentService(IStudentRepostriy studentRepository)
        {
            _studentRepository = studentRepository;
        }

    }
}
