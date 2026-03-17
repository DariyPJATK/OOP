using System.Xml.Serialization;
using OOP.Domain.Users;
using OOP.Domain.Equipment;
using OOP.Services;

var service = new  RentalServices();
var laptop = new Laptop("Dell XPS", "I7", 16);
var projector = new Projector("Epson X200", 3000, "1080p");
var camera = new Camera("Canon EOS", 24, true);

service.AddEquipment(laptop);
service.AddEquipment(projector);
service.AddEquipment(camera);

var student = new Student("Dariy", "Bairak");
var employee = new Employee("Kakhar", "Kulyk");

service.AddUser(student);
service.AddUser(employee);
Console.WriteLine("__DEMO OF RENT____");
var rental1 = service.RentEquipment(student, laptop, 3);
Console.WriteLine("Student rented laptop");
try
{
    service.RentEquipment(student, projector, 3);
    service.RentEquipment(student, camera, 3);
}
catch (Exception e)
{
    Console.WriteLine($"Invalid operation: {e.Message}");
}
service.ReturnEquipment(rental1);
Console.WriteLine("Student returned laptop");
Console.WriteLine("List of overdue rentals:");
foreach (var r in service.getOverdueRentals())
{
    Console.WriteLine($"{r.Equipment.Name} rented by {r.User.FirstName}");
}