using api_hexagonal.Domain;

namespace api_hexagonal.Interfaces.IRepository
{
    public interface IStudentRepository
    {
        public void Create(Student student);
        public Student GetStudentByName(string StudentName);
        public List<Student> GetList();
        public Student FindById(Guid id);
        public void Delete(Student student);
        public Student Update(Student student);
        public Student FindByEmail(string email);
    }
}
