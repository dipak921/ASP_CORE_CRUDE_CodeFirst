using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ASP_CORE_CRUDE_CodeFirst.Models
{
    public class Employee
    {
        [Key]
        [DisplayName("Id")]
        public int Emp_Id{ get; set; }

        [Required,DisplayName("Name")]
        public string Emp_Name{ get; set; }

        [Required, DisplayName("Age")]
        public int Emp_Age { get; set; }

        [Required, DisplayName("Gender")]
        public string Emp_Gender { get; set; }

        [Required, DisplayName("Date of Joingn")]
        public DateTime DOJ {  get; set; }

        [Required, DisplayName("Designation")]
        public string Designation {  get; set; }
        [Required]
        public int Salary { get; set; }


    }
}
