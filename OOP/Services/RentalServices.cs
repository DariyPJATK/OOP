using OOP.Domain.Users;
using OOP.Domain.Rental;
using OOP.Domain.Rules;
using OOP.Domain.Equipment;


namespace OOP.Services;

public class RentalServices
{
    private List<User> users = new();
    private List<Equipment> equipments = new();
    private List<Rental> rentals = new();

    public void AddUser(User user)
    {
        users.Add(user);
    }

    public void AddEquipment(Equipment item)
    {
        equipments.Add(item);
    }
    public IEnumerable<Equipment> GetEquipments()=> equipments;
    public IEnumerable<Equipment> GetAvailableEquipment()=>equipments.Where(e => e.IsAvailable);

    public Rental RentEquipment(User user, Equipment item, int days)
    {
        if (!item.IsAvailable)
            throw new Exception("Not available equipment");
        int activeRentals = rentals.Count(r=>r.User == user && !r.IsReturned);
        int limit = RentalRules.GetRentalLimit(user);
        if (activeRentals >= limit)
            throw new Exception("User exceeded rental limit");
        var rental = new Rental(user, item,days);
        item.IsAvailable = false;
        rentals.Add(rental);
        return rental;
    }

    public void ReturnEquipment(Rental rental)
    {
        DateTime returnDate = DateTime.Now;
        decimal penalty = RentalRules.CalculatePenalty(rental.DueDate, returnDate);
        rental.Return(returnDate,penalty);
        rental.Equipment.IsAvailable = true;
    }
    public IEnumerable<Rental> GetUserRentals(User user)=>rentals.Where(r=>r.User==user&&!r.IsReturned);
    public IEnumerable<Rental> getOverdueRentals()=>rentals.Where(r=>!r.IsReturned && r.DueDate < DateTime.Now);
    public IEnumerable<Rental> GetAllRentals()=>rentals;
}