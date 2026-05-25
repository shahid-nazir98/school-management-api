using Dapper;
using SchoolApp.API.Data;
using SchoolApp.API.Models;

namespace SchoolApp.API.Services
{
    public class FeeService
    {
        private readonly DapperContext _context;

        public FeeService(DapperContext context)
        {
            _context = context;
        }

        public async Task AddFee(Fee fee)
        {
            using var connection = _context.CreateConnection();

            var query = @"INSERT INTO Fees (StudentId, Amount, Status, Date)
                          VALUES (@StudentId, @Amount, @Status, @Date)";

            await connection.ExecuteAsync(query, fee);
        }

        public async Task<IEnumerable<Fee>> GetByStudent(int studentId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<Fee>(
                "SELECT * FROM Fees WHERE StudentId = @StudentId",
                new { StudentId = studentId });
        }
        public async Task<IEnumerable<StudentFeeDto>> GetAllStudentFees()
{
    using var connection = _context.CreateConnection();

    var query = @"
        SELECT 
            s.Name as StudentName,
            s.Class as Class,
            IFNULL(SUM(f.Amount), 0) as TotalFees,
            IFNULL(SUM(CASE WHEN f.Status = 'Pending' THEN f.Amount ELSE 0 END), 0) as PendingFees
        FROM Students s
        LEFT JOIN Fees f ON s.Id = f.StudentId
        GROUP BY s.Id, s.Name, s.Class
    ";

    return await connection.QueryAsync<StudentFeeDto>(query);
}
    }
}