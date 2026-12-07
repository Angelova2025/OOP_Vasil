namespace vasko_zad_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
         LibrarianRobot robot1 = new LibrarianRobot("Bukvi");
            DeliveryRobot robot2 = new DeliveryRobot("Roli");

            robot1.introduce();
            robot1.FinBook("Malkiq gushter");

            robot2.introduce();
            robot2.DeliverTO(204);




        }
    }
}
