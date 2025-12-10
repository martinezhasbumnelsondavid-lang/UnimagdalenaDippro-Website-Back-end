using System.ComponentModel.DataAnnotations;

public class ContactInfoCreateDTO
{
    [Required]
    public string Director { get; set; }

    [Required]
    public string Email { get; set; }

    public string Phone { get; set; }

    [Required]
    public string Location { get; set; }
}
