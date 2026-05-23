using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs_otomasyonu
{
    [Table ("Table_StudentCourse")]
    internal class StudentCourse
    {
        [Key] 
        public int stucou_ıd {  get; set; }

        [ForeignKey ("Student")]
        public int student_ıd { get; set; }

        [ForeignKey ("Course")]
        public int course_ıd { get; set; }


        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
