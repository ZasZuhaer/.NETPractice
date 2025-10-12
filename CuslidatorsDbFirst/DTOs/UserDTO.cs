using CuslidatorsDbFirst.CustomValidators;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CuslidatorsDbFirst.DTOs
{
    public class UserDTO
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public string username { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        [StrongPassword]
        public string password { get; set; }
        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime date_of_birth { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public int age { get; set; }
        public string photo { get; set; }
    }
}