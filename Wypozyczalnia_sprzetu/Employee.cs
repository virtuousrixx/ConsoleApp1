namespace Wypozyczalnia_sprzetu;

public class Employee : User
{
    public override int MaxActiveRentals => 5;
}