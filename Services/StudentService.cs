using Dapper;
using SchoolApp.API.Data;
using SchoolApp.API.Models;

namespace SchoolApp.API.Services
{
    public class StudentService
    {
        private readonly DapperContext _context;

        public StudentService(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Student>("SELECT * FROM Students");
        }

        public async Task<Student> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Student>(
                "SELECT * FROM Students WHERE Id = @Id", new { Id = id });
        }

        public async Task Add(Student student)
        {
            using var connection = _context.CreateConnection();

            var query = @"INSERT INTO Students (Name, Class, Section, ParentPhone)
                          VALUES (@Name, @Class, @Section, @ParentPhone)";

            await connection.ExecuteAsync(query, student);
        }

        public async Task Update(Student student)
        {
            using var connection = _context.CreateConnection();

            var query = @"UPDATE Students 
                          SET Name = @Name,
                              Class = @Class,
                              Section = @Section,
                              ParentPhone = @ParentPhone
                          WHERE Id = @Id";

            await connection.ExecuteAsync(query, student);
        }

        public async Task Delete(int id)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "DELETE FROM Students WHERE Id = @Id", new { Id = id });
        }
    }
}