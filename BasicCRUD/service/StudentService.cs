using BasicCRUD.Models;
using BasicCRUD.Repositories;

namespace BasicCRUD.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Student>> GetAll()
    {
        return _repository.GetAll();
    }

    public Task<Student?> GetById(int id)
    {
        return _repository.GetById(id);
    }

    public Task<int> Add(Student student)
    {
        return _repository.Add(student);
    }

    public Task<int> Update(int id, Student student)
    {
        return _repository.Update(id, student);
    }

    public Task<int> Delete(int id)
    {
        return _repository.Delete(id);
    }
}