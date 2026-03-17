using OOP.Domain.Users;
using OOP.Domain.Rental;
using OOP.Domain.Rules;
using OOP.Domain.Equipment;


namespace OOP.Domain.Users;

public class RentalServices
{
    private List<User> users = new();
    private List<Equipment.Equipment> equipments = new();
    private List<Rental.Rental> rentals = new();

    public void AddUser(User user)
    {
        users.Add(user);
    }

    public void AddEquipment(Equipment.Equipment item)
    {
        equipments.Add(item);
    }
    public IEnumerable<Equipment.Equipment> GetEquipments()=>equipment;
    public IEnumerable<Equipment.Equipment> GetAvailableEquipment()=>equipments.Where(e => e.IsAvailable);

    public Rental.Rental RentEquipment(User user, Equipment.Equipment item, int days)
    {
        if (!item.IsAvailable)
            throw new Exception("Not available equipment");
        int activeRentals = rentals.Count(r=>r.User == user && !r.IsReturned);
        int limit = RentalRules.GetRentalLimit(user);
        if (activeRentals >= limit)
            throw new Exception("User exceeded rental limit");
        var rental = new Rental.Rental(user, item,days);
        item.IsAvailable = false;
        rentals.Add(rental);
        return rental;
    }

    public void ReturnEquipment(Rental.Rental rental)
    {
        DateTime returnDate = DateTime.Now;
        decimal penalty = RentalRules.CalculatePenalty(rental.DueDate, returnDate);
        rental.Return(returnDate,penalty);
        rental.Equipment.IsAvailable = true;
    }
    public IEnumerable<Rental.Rental> GetUserRentals(User user)=>rentals.Where(r=>r.User==user&&!r.IsReturned);
    public IEnumerable<Rental.Rental> getOverdueRentals()=>rentals.Where(r=>!r.IsReturned && r.DueDate < DateTime.Now);
    public IEnumerable<Rental.Rental> GetAllRentals()=>rentals;
}