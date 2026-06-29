namespace CardProject.Models
{
    public class ChitModel
    {
        public int Id { get; set; }
        public string ChitName { get; set; }
        public decimal ChitAmount { get; set; }
        public DateTime BidDate { get; set; }
        public DateTime ChitStartDate { get; set; }
        public DateTime ChitEndDate { get; set; }
        public int NumberOfMonth { get; set; }
        public int NofMember { get; set; }
        public int CompanyChit { get; set; }
        public int UserId { get; set; }
	}
}
