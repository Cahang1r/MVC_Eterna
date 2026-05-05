namespace Eterna101.Models
{
    public class TeamMember : BaseEntity
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        public ICollection<SocialMediaLink> SocialMediaLinks { get; set; }

    }
}
