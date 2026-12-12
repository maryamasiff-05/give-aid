using GiveAid.Models;

namespace GiveAid.ViewModels
{
    public class HomeViewModel
    {
        public List<Cause> Causes { get; set; } = new();
        public List<Programme> UpcomingProgrammes { get; set; } = new();
        public List<NGO> FeaturedNGOs { get; set; } = new();
        public List<Partner> Partners { get; set; } = new();
        public List<Gallery> GalleryItems { get; set; } = new();
        public Dictionary<int, decimal> CauseRaisedAmounts { get; set; } = new();

        // Impact Statistics (Database-driven)
        public decimal TotalDonationsAmount { get; set; }
        public int TotalDonationsCount { get; set; }
        public int RegisteredNGOsCount { get; set; }
        public int PeopleHelpedCount { get; set; }
        public int ProgrammesConductedCount { get; set; }
    }
}
