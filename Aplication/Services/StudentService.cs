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

    public void CreateStudent(CreateStudentDTO createStudentDTO)
    {
     
            if (createStudentDTO == null)
            {
                throw new Exception("A informação passada está invalida");
            }

            if (string.IsNullOrWhiteSpace(createStudentDTO.Name))
            {
                throw new ArgumentException("O nome do aluno é obrigatório");
            }

            if (createStudentDTO.Name.Length > 50)
            {
                throw new ArgumentException("O nome do aluno deve conter no máximo 50 caracteres");
            }

            if (!createStudentDTO.Email.EndsWith("@faculdade.edu"))
            {
                throw new ArgumentException("O email deve conter o domínio @faculdade.edu");
            }

            Student studentOld = this._repository.FindByEmail(createStudentDTO.Email);
            if (studentOld != null)
            {
                throw new InvalidOperationException("O email já foi cadastrado");
            }

            Student newStudent = new Student
            {
                Email = createStudentDTO.Email,
                Name = createStudentDTO.Name,
                Password = null
            };
            
            _repository.Create(newStudent);
        
       
    }

    public Student GetStudentByName(string StudentName)
    {
        return _repository.GetStudentByName(StudentName);
    }

    public List<Student> GetList()
    {
        return _repository.GetList();
    }

    public Student GetStudentById(Guid id)
    {
        return _repository.FindById(id);
    }

    public Student FindByEmail(string email)
    {
        return _repository.FindByEmail(email);
    }
}