namespace MVCFrontTemplate.Models
{
    public class SocialMedia : BaseEntity
    {
        public string Icon { get; set; }
        public string Url { get; set; }

        public int TeamMemberId { get; set; }
        public TeamMember TeamMember { get; set; }
    }
}