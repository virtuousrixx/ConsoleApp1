namespace Wypozyczalnia_sprzetu;

public class Student : User
{
    public override int MaxActiveRentals => 2;
}