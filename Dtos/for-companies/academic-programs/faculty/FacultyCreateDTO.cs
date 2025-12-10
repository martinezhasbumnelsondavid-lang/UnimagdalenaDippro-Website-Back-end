using System.ComponentModel.DataAnnotations;

public class FacultyCreateDTO
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; }
}