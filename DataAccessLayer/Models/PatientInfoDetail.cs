using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class PatientInfoDetail
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(25)]
        public string PatientName { get; set; }=string.Empty;

        [Required]
        public int Age { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; }=string.Empty;

        [Required]
        [StringLength(4)]
        public string BloodGroup { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string EmailID { get; set; } = string.Empty;
    }
}
