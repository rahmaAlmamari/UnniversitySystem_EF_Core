using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnniversitySystem_EF_Core.Repositories
{
    public class StudentRepostriy
    {
        //to create private field for the DbContext ...
        private readonly UniversityDbContext _context;
        //to create StudentRepostriy constructor ...
        public StudentRepostriy(UniversityDbContext context)
        {  
            _context = context; 
        }

    }
}
