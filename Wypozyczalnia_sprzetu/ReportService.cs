namespace Wypozyczalnia_sprzetu;

public class ReportService
{
    public void PrintReport(List<Equipment> equipment, IEnumerable<Rental> rentals)
    {
        Console.WriteLine("=== RAPORT ===");

        Console.WriteLine($"Wszystkich sprzętów: {equipment.Count}");
        Console.WriteLine($"Dostępnych: {equipment.Count(e => e.IsAvailable)}");
        Console.WriteLine($"Wypożyczonych: {equipment.Count(e => !e.IsAvailable)}");

        Console.WriteLine($"Aktywne wypożyczenia: {rentals.Count(r => !r.IsReturned)}");
        Console.WriteLine($"Przeterminowane: {rentals.Count(r => !r.IsReturned && r.DueDate < DateTime.Now)}");
    }
}