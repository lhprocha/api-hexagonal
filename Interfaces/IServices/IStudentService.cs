using api_hexagonal.DTO;
using api_hexagonal.Domain;

namespace api_hexagonal.Interfaces.IServices
{
    public interface IStudentService
    {
        public void CreateStudent(CreateStudentDTO CreateStudentDTO);
        public Student GetStudentByName(string StudentName);
        public List<Student> GetList();
        public Student GetStudentById(int Id);

        public Student FindByEmail(string email);
    }
}
