using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ERSystem.EF.Tables
{
    public class Student
    {
        [Key]
        public int id { get; set;}
        [Column(TypeName = "VARCHAR")]
        [Required]
        public string name { get; set;}
        public int r_id {  get; set;}
    }
}