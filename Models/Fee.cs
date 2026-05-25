namespace SchoolApp.API.Models
{
    public class Fee
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public double Amount { get; set; }
        public string Status { get; set; } // Paid / Pending
        public string Date { get; set; }
    }
}