using System.ComponentModel.DataAnnotations;
public class FacultyUpdateDTO
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; }
}