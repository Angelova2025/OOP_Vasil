namespace Vasil_zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
Character hero = new Character("leo");
            Dragon dragon = new Dragon("ibriqm");
            Wizard wizard = new Wizard("Gosho losho");
            hero.Speak();
            dragon.Speak();
            wizard.Speak();
        }
    }
}
