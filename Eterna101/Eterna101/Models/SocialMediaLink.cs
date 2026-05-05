namespace Eterna101.Models
{
    public class SocialMediaLink : BaseEntity
    {
        public string Icon { get; set; }
        public string Url { get; set; }

        public int TeamMemberId { get; set; }
        public TeamMember TeamMember { get; set; }
    }
}