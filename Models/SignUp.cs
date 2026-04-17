using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthSystem.Models;

public partial class SignUp
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Name")]
    public string UserName { get; set; } = null!;
    
    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage = "Only Gmail allowed")]
    public string Email { get; set; } = null!;

    [Required]
        [Phone]
        [Display(Name = "Phone Number")]
    [RegularExpression(@"^\+?\d{10}$", ErrorMessage = "Invalid phone number")]
    public string Phone { get; set; } = null!;

    [Display(Name = "Profile Image")]
    public string? Img { get; set; }

    [NotMapped]
    public IFormFile? ImageFile { get; set; }
    
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    public string Paswd { get; set; } = null!;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Conform Password")]
    [Compare("Paswd", ErrorMessage = "Password not Match !")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    [NotMapped]
    public string CPaswd { get; set; } = null!;
}
