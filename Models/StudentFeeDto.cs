namespace SchoolApp.API.Models
{
    public class StudentFeeDto
    {
        public string StudentName { get; set; }
        public string Class { get; set; }
        public double TotalFees { get; set; }
        public double PendingFees { get; set; }
    }
}