using BasicCRUD.Models;

namespace BasicCRUD.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAll();
    Task<Student?> GetById(int id);
    Task<int> Add(Student student);
    Task<int> Update(int id, Student student);
    Task<int> Delete(int id);
}