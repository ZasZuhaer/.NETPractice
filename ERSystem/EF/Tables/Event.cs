using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ERSystem.EF.Tables
{
    public class Event
    {
        [Key]
        public int id {  get; set; }
        [Column(TypeName = "VARCHAR")]
        [Required]
        public string name { get; set; }

        public int no_of_regs { get; set; }
        public int available_regs { get; set; }
        [ForeignKey("students")]
        public List<int> s_ids { get; set; }
        public virtual List<Student> students { get; set; }


    }
}