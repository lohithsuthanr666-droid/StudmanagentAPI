using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models;

public class Student
{
    // The server creates the Id automatically, so you don't send it in POST.
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Range(16, 100, ErrorMessage = "Age must be between 16 and 100.")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Course is required.")]
    [StringLength(50, ErrorMessage = "Course cannot be longer than 50 characters.")]
    public string Course { get; set; } = string.Empty;
}
