using Domain;
using Infrastructure.Data;
using Infrastructure.StudentRepository;

var context = new DataConext();
var repo = new StudentRepository(context);

// var list = repo.GetAll();

// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} {item.FullName}");
// }

var student = new Student
{
  FullName = "Akbar",
  Age = 18,
  Address = "Kanibadam"  
};
int newId = repo.AddStudent(student);
System.Console.WriteLine($"Студент добавлен ID {newId}");



var student1 = new Student
{
  FullName = "Amir",
  Age = 8,
  Address = "Kanibadam"  
};
int newId1 = repo.AddStudent(student1);
System.Console.WriteLine($"Студент добавленс ID {newId1}");