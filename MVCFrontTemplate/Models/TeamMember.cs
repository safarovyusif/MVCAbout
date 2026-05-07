using System.Collections.Generic;

namespace MVCFrontTemplate.Models
{
    public class TeamMember : BaseEntity
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }

        public ICollection<SocialMedia> SocialMedias { get; set; }
    }
}