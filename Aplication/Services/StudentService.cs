using api_hexagonal.Domain;
using api_hexagonal.DTO;
using api_hexagonal.Interfaces.IRepository;
using api_hexagonal.Interfaces.IServices;

namespace api_hexagonal.Aplication.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        this._repository = repository;
    }

    public void SchoolEnrollment(CreateStudentDTO studentDto)
    {
        try 
        {
            if (studentDto == null)
            {
               throw new Exception("A informação passada está invalida");
            }

            if (studentDto.Name = null) 
            {
                throw new Exception("O nome do aluno é obrigatório");
            }

            if (studentDto.Name.Length > 50)
            {
                throw new Exception("O nome do aluno deve conter no máximo 50 caracteres");
            }

            if (studentDto.Email.TrimEnd() != "@faculdade.edu")
            {
                throw new Exception("O email deve conter o domínio @faculdade.edu");
            } 

            Student studentOld = this._repository.FindByEmail(studentDto.Email);
            if (studentOld != null) 
            {
                throw new Exception("O email já foi cadastrado");
            }

            Student newStudent = new Student(); 
            newStudent.Email = studentDto.Email;
            newStudent.Name = studentDto.Name;
            newStudent.Password = null;
            this._repository.Create(newStudent);
        }
        catch (Exception ex) 
        { 
            throw new Exception(ex.Message);
        }
    }

    public void CreateStudent(CreateStudentDTO CreateStudentDTO)
    {
        throw new NotImplementedException();
    }

    public List<Student> GetList()
    {
        throw new NotImplementedException();
    }

    public Student GetStudentById(int Id)
    {
        throw new NotImplementedException();
    }

    public Student GetStudentByName(string StudentName)
    {
        throw new NotImplementedException();
    }
}