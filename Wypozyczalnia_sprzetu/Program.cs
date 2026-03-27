namespace Wypozyczalnia_sprzetu;

class Program
{
    static void Main()
    {
        var rentalService = new RentalService();
        var reportService = new ReportService();
        var penalty = new SimplePenaltyPolicy();

        var equipment = new List<Equipment>();

        // sprzęt
        var laptop = new Laptop { Name = "Dell", RamGb = 16, Cpu = "i7" };
        var camera = new Camera { Name = "Canon", Megapixels = 24, IsDigital = true };

        equipment.Add(laptop);
        equipment.Add(camera);

        // użytkownicy
        var student = new Student { FirstName = "Jan", LastName = "Kowalski" };
        var employee = new Employee { FirstName = "Anna", LastName = "Nowak" };

        // OK
        var rental = rentalService.RentEquipment(student, laptop, 2);

        // błąd
        try
        {
            rentalService.RentEquipment(student, laptop, 2);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        // zwrot po terminie
        rental.Return(DateTime.Now.AddDays(5), penalty);

        Console.WriteLine($"Kara: {rental.Penalty}");

        // raport
        reportService.PrintReport(equipment, rentalService.GetAll());
    }
}