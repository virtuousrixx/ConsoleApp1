namespace Wypozyczalnia_sprzetu;

public abstract class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public abstract int MaxActiveRentals { get; }
}