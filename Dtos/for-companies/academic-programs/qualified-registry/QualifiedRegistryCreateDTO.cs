using System.ComponentModel.DataAnnotations;
public class QualifiedRegistryCreateDTO
{
    [Required]
    public string Resolution { get; set; }

    [Required]
    public string Validity { get; set; }
}