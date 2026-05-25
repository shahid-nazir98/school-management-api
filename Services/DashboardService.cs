using Dapper;
using SchoolApp.API.Data;

namespace SchoolApp.API.Services
{
    public class DashboardService
    {
        private readonly DapperContext _context;

        public DashboardService(DapperContext context)
        {
            _context = context;
        }

        public async Task<object> GetStats()
        {
            using var connection = _context.CreateConnection();

            var totalStudents = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Students");

            var totalFees = await connection.ExecuteScalarAsync<double>(
                "SELECT IFNULL(SUM(Amount),0) FROM Fees WHERE Status = 'Paid'");

            var pendingFees = await connection.ExecuteScalarAsync<double>(
                "SELECT IFNULL(SUM(Amount),0) FROM Fees WHERE Status = 'Pending'");

            var presentCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Attendance WHERE Status = 'Present'");

            var absentCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Attendance WHERE Status = 'Absent'");

            return new
            {
                totalStudents,
                totalFees,
                pendingFees,
                presentCount,
                absentCount
            };
        }
    }
}