using GameApp.Libraries.Interfaces;

namespace GameApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("<----------------------------->");
            Shield shield = new Shield("Iron Shield", 50);
            shield.ShowInfo();
            shield.UseItem();

            Console.WriteLine("<----------------------------->");

            Potion potion = new Potion("Health Potion", 100);
            potion.ShowInfo();
            potion.UseItem();
        }
    }
}