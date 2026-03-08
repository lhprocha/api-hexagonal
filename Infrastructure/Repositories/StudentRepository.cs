using api_hexagonal.Domain;
using api_hexagonal.Interfaces.IRepository;
using api_hexagonal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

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
        Student student = _database.Students
            .Select(usr => usr)
            .Where(usr => usr.Name == StudentName)
            .FirstOrDefault();

        return student;
    }

    public List<Student> GetList()
    {
        return _database.Students.ToList();
    }

    public Student FindById(Guid id)
    {
        return _database.Students
        .FirstOrDefault(student => student.Id == id);
    }

    public void Delete(Student student)
    {
        _database.Students.Remove(student);
        _database.SaveChanges();

    }

    public Student Update(Student student)
    {
        _database.Students.Update(student);
        _database.SaveChanges();
        return student;

    }

    public Student FindByEmail(string email)
    {
        return _database.Students
        .FirstOrDefault(student => student.Email == email);
    }
}