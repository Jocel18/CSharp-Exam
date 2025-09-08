using GameApp.Libraries.Interfaces;

namespace GameApp.Libraries.Abstract
{
    public abstract class GameItem
    {
        public String Name;

        public GameItem(String ItemName)
        {
            this.Name = ItemName;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Item: " + this.Name);
        }
        public abstract void UseItem();
    }

}