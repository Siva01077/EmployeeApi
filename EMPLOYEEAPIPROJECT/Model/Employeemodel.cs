using System.ComponentModel.DataAnnotations;
namespace EMPLOYEEAPIPROJECT.Model
{
    public class Employeemodel
    {
        [Key]
        public int Employee_id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Range(1000000000, 9999999999, ErrorMessage = "phone number must be between 0 and 9")]
        public long Phone { get; set; }
        [Range(18, 60)]
        public int Age { get; set; }
    }
}
