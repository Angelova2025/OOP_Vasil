namespace vasil_interface_2
{
    class Program
    {
        static void Main()
        {
            IDelivery bicycle = new BicycleDelivery();
            IDelivery car = new CarDelivery();
            bicycle.Deliver("ul. Roza 5");
            car.Deliver("ul. Kazan 3 ");
        }
    }
}
