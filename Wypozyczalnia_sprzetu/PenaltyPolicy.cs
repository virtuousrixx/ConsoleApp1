namespace Wypozyczalnia_sprzetu;

public interface IPenaltyPolicy
{
    decimal CalculatePenalty(DateTime dueDate, DateTime returnDate);
}

public class SimplePenaltyPolicy : IPenaltyPolicy
{
    private const decimal DailyPenalty = 5;

    public decimal CalculatePenalty(DateTime dueDate, DateTime returnDate)
    {
        if (returnDate <= dueDate)
            return 0;

        int daysLate = (returnDate - dueDate).Days;
        return daysLate * DailyPenalty;
    }
}