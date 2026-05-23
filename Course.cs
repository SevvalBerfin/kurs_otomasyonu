using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs_otomasyonu
{
    [Table ("Table_Course")]
    internal class Course
    {
        [Key]
        public int course_ıd {  get; set; }

        [Required, MaxLength (50)]
        public string course_name { get; set; }

        [Required, MaxLength(50)]
        public string course_teacher { get; set; }

        [Required]
        public decimal course_price { get; set; }

        [Required]
        public int course_hour { get; set; }

        [ForeignKey ("Department")]
        public int department_ıd { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<StudentCourse> StudentCourses { get; set; }


    }
}
