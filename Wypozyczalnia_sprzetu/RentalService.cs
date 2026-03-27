namespace Wypozyczalnia_sprzetu;

public class RentalService
{
    private readonly List<Rental> _rentals = new();

    public Rental RentEquipment(User user, Equipment equipment, int days)
    {
        if (!equipment.IsAvailable)
            throw new Exception("Sprzęt niedostępny");

        int active = _rentals.Count(r => r.User == user && !r.IsReturned);

        if (active >= user.MaxActiveRentals)
            throw new Exception("Limit wypożyczeń przekroczony");

        var rental = new Rental
        {
            User = user,
            Equipment = equipment,
            RentDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(days)
        };

        equipment.MarkUnavailable();
        _rentals.Add(rental);

        return rental;
    }

    public void ReturnEquipment(Rental rental, IPenaltyPolicy policy)
    {
        rental.Return(DateTime.Now, policy);
        rental.Equipment.MarkAvailable();
    }

    public IEnumerable<Rental> GetAll() => _rentals;

    public IEnumerable<Rental> GetUserRentals(User user)
        => _rentals.Where(r => r.User == user && !r.IsReturned);

    public IEnumerable<Rental> GetOverdue()
        => _rentals.Where(r => !r.IsReturned && r.DueDate < DateTime.Now);
}