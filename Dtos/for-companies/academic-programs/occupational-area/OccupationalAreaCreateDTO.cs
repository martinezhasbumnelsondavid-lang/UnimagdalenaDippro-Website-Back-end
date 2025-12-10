using System.ComponentModel.DataAnnotations;
public class OccupationalAreaCreateDTO
{
    [Required]
    public string Area { get; set; }

    [Required]
    public string Description { get; set; }
}