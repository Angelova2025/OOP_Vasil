namespace vasil_interface_3
{
    class Program
    {
        static void Main()
        {
            IReward coin = new Coin();
            IReward crystal = new Crystal();
        int total = 2 * coin.GetPoints() + crystal.GetPoints();

            Console.WriteLine($"Obshto tochki: {total}");

        }
    }
}
