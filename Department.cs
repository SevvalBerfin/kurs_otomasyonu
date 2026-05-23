using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs_otomasyonu
{
    [Table("Table_Department")]
    internal class Department
    {
        [Key]
        public int department_ıd {  get; set; }

        [Required, MaxLength(50)]
        public string department_name { get; set; }

        public virtual ICollection<Course> Courses { get; set; }


    }
}
