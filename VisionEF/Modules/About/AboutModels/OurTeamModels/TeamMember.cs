namespace VisionEF.Modules.About.AboutModels.OurTeamModels
{
    internal class TeamMember
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string İmagePath { get; set; }   
        public string FullName { get; set; }
        public string Position { get; set; }
        public string WorkplaceAddress { get; set; }

    }
}
