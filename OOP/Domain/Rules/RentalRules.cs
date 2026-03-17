using OOP.Domain.Users;

namespace OOP.Domain.Rules;

public static class RentalRules
{
    public static int GetRentalLimit(User user)
    {
        if (user is Student) return 2;
        if (user is Employee) return 5;
        return 1;
    }

    public static decimal CalculatePenalty(DateTime dueDate, DateTime returnDate)
    {
        if (returnDate <= dueDate)
        {
            return 0;
        }
        int daysLate = (returnDate - dueDate).Days;
        return daysLate*5;
    }
}