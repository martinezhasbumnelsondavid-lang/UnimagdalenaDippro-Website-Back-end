using System.ComponentModel.DataAnnotations;

public class LearningOutcomeCreateDTO
{
    [Required]
    public string Code { get; set; }

    [Required]
    public string Description { get; set; }
}
