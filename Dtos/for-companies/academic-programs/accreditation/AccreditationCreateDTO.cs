using System.ComponentModel.DataAnnotations;
public class AccreditationCreateDTO
{
    [Required]
    public string Type { get; set; }

    [Required]
    public string Entity { get; set; }

    public string Resolution { get; set; }
    public string Year { get; set; }
    public string Validity { get; set; }
}