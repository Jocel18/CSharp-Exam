using GameApp.Libraries.Abstract;

namespace GameApp.Libraries.Interfaces{
    public class Potion : GameItem
    {
        private int HealAmount;

        public Potion(String name, int healAmount) : base(name)
        {
            this.HealAmount= healAmount;
        }
        public override void UseItem()
        {
            Console.WriteLine("You drank " + this.Name + "Restored " + this.HealAmount);
        }
}
}