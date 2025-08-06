using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnniversitySystem_EF_Core.Models
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }
        [MaxLength(15)]
        public string StudentName { get; set; }
        [EnumDataType(typeof(Gender))]
        public Gender StudentGender { get; set; }
        public int StudentMarkes { get; set; }
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        public string StudentEmail { get; set; }

    }
}
