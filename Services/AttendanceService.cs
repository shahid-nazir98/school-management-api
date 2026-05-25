using Dapper;
using SchoolApp.API.Data;
using SchoolApp.API.Models;

namespace SchoolApp.API.Services
{
    public class AttendanceService
    {
        private readonly DapperContext _context;

        public AttendanceService(DapperContext context)
        {
            _context = context;
        }

        public async Task MarkAttendance(Attendance attendance)
        {
            using var connection = _context.CreateConnection();

            var query = @"INSERT INTO Attendance 
                          (StudentId, Date, Status, MarkedBy)
                          VALUES (@StudentId, @Date, @Status, @MarkedBy)";

            await connection.ExecuteAsync(query, attendance);
        }

        public async Task<IEnumerable<Attendance>> GetByStudent(int studentId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<Attendance>(
                "SELECT * FROM Attendance WHERE StudentId = @StudentId",
                new { StudentId = studentId });
        }
    }
}