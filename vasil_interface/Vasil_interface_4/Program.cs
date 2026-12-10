namespace Vasil_interface_4
{
     class Program
    {
        static void Main()
        {
            ITicket student = new StudentTicket();
            ITicket regular = new RegularTicket();
            int studentPrice = regular.CalculatePrice(3);
            int regularPrice = regular.CalculatePrice(2);

            Console.WriteLine($"Uchenicheski bilet: {studentPrice}");
            Console.WriteLine($"Standartni bileti:{regularPrice}");
            Console.WriteLine($"Obshto za grupata {studentPrice+ regularPrice}");
        }
    }
}
