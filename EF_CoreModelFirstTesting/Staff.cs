using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CoreModelFirstTesting
{
    [Table("Tbl_Staffs")]
    public class Staff
    {
        [Key]
        [Column("Id")]
        public int StaffId { get; set; }
        [Column("Name")]
        public string StaffName { get; set; }
    }
}
