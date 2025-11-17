namespace dippro_website_backEnd.DTOs
{
    public class PrePracticasSupportResourceDto
    {
        public int IdDto { get; set; }

        public string TitleDto { get; set; } = string.Empty;

        public string? DescriptionDto { get; set; }

        public string ResourceTypeDto { get; set; } = string.Empty;

        public string? FileUrlDto { get; set; }

        public string? ThumbnailUrlDto { get; set; }

        public string? DurationDto { get; set; }

        public string? CategoryDto { get; set; }

        public long? FileSizeDto { get; set; }
    }
}