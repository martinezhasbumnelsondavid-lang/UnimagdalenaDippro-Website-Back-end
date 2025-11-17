namespace dippro_website_backEnd.Dtos
{
    public class TeamMemberDto
    {
        public int IdDto { get; set; }
        public string NameDto { get; set; } = string.Empty;
        public string RoleDto { get; set; } = string.Empty;
        public string DescriptionDto { get; set; } = string.Empty;
        public string ImageUrlDto { get; set; } = string.Empty;
    }
}