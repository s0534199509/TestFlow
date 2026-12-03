using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public enum ERole { Tester,Developer}
    public class Users
    {
        public int Id { get; set; }
        [Required]
        [StringLength(9)]
        public string NationalId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(150)]
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public ERole Role { get; set; }


    }
}
