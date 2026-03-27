namespace Wypozyczalnia_sprzetu;

public class Rental
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Equipment Equipment { get; set; }
    public User User { get; set; }

    public DateTime RentDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; private set; }

    public decimal Penalty { get; private set; }

    public bool IsReturned => ReturnDate.HasValue;

    public void Return(DateTime returnDate, IPenaltyPolicy policy)
    {
        ReturnDate = returnDate;
        Penalty = policy.CalculatePenalty(DueDate, returnDate);
    }
}