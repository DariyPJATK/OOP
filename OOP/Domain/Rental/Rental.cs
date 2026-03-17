using OOP.Domain.Users;
using OOP.Domain.Equipment;
namespace OOP.Domain.Rental;

public class Rental
{
    public Guid Id { get; private set; }
    public User User { get; }
    public Equipment.Equipment Equipment { get; }
    public DateTime RentalDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public decimal Penalty { get; private set; }
    public bool IsReturned => ReturnDate != null;

    public Rental(User user, Equipment.Equipment equipment, int days)
    {
        Id = Guid.NewGuid();
        User = user;
        Equipment = equipment;
        RentalDate = DateTime.Now;
        DueDate = RentalDate.AddDays(days);
    }

    public void Return(DateTime returnDate, decimal penalty)
    {
        ReturnDate = returnDate;
        Penalty = penalty;
    }
}