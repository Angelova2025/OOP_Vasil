namespace vasil_interface
{
     class Program
    {
        static void Main()
        {
            IAnimal animal = new Dog();
            animal.MakeSound();
            animal = new Cat();
            animal.MakeSound();
        }
    }
}
