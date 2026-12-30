using BasicCRUD.Data;
using BasicCRUD.Models;
using Dapper;

namespace BasicCRUD.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly DbConnectionFactory _factory;

    public StudentRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<Student>> GetAll()
    {
        using var connection = _factory.CreateConnection();

        return await connection.QueryAsync<Student>(
            "SELECT * FROM students"
        );
    }

    public async Task<Student?> GetById(int id)
    {
        using var connection = _factory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Student>(
            "SELECT * FROM students WHERE id = @Id",
            new { Id = id }
        );
    }

    public async Task<int> Add(Student student)
    {
        using var connection = _factory.CreateConnection();

        return await connection.ExecuteAsync(
            "INSERT INTO students (name, email, department, age) VALUES (@Name, @Email, @Department, @Age)",
            student
        );
    }

    public async Task<int> Update(int id, Student student)
    {
        using var connection = _factory.CreateConnection();

        return await connection.ExecuteAsync(
            "UPDATE students SET name = @Name, email = @Email, department = @Department, age = @Age WHERE id = @Id",
            new
            {
                student.Name,
                student.Email,
                student.Department,
                student.Age,
                Id = id
            }
        );
    }

    public async Task<int> Delete(int id)
    {
        using var connection = _factory.CreateConnection();

        return await connection.ExecuteAsync(
            "DELETE FROM students WHERE id = @Id",
            new { Id = id }
        );
    }
}