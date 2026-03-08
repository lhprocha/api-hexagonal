namespace api_hexagonal.Domain
{
    public class Student
    {
        public Guid Id { get; set; }
        public String Name { get; set; }

        public String Email { get; set; }

        public String? Password { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime RemovedAt { get; set; }
        
    }
}
