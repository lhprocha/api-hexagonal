using api_hexagonal.Domain;
using api_hexagonal.Interfaces.IRepository;
using Microsoft.AspNetCore.Identity;

public class StudentRepository : IStudentRepository
{
    private readonly Context _database;

    public StudentRepository(Context db)
    {
        this._database = db;
    }

    public void Create(Student student)
    {
        try
        {
            this._database.Students.Add(student);
            this._database.SaveChanges();
        }
        catch (Exception ex)
        {
           throw new Exception(ex.Message);
        }   
    }

    public Student GetStudentByName(string StudentName)
    {
        Student student = this._database.Students
            .Select(usr => usr)
            .Where(usr => usr.Name == StudentName)
            .FirstOrDefault();

        return student;
    }

    public List<Student> GetList()
    {
        throw new Exception("Method not implemented");
    }

    public Student GetStudentById(int Id)
    {
        throw new Exception("Method not implemented");
    }

    public void Delete(Student student)
    {
        throw new Exception("Method not implemented");

    }

    public Student Update(Student student)
    {
        throw new Exception("Method not implemented");

    }

    public Student FindById(Guid id)
    {
        throw new NotImplementedException();
    }
}