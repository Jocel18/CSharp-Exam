using GameApp.Libraries.Abstract;

namespace GameApp.Libraries.Interfaces{
    public class Shield : GameItem
    {
        private int Defense;

        public Shield(String name, int defense) : base(name)
        {
            this.Defense = defense;
        }
        public override void UseItem()
        {
            Console.WriteLine("You equipped " + this.Name + "Defense increased by " + this.Defense);
        }
}
}