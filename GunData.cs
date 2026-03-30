using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap30._3
{
    internal class GunData
    {
        public static Dictionary<string, Dictionary<int, GunStats>> data
        = new Dictionary<string, Dictionary<int, GunStats>>();

        public static void Init()
        {
            data["Rifle"] = new Dictionary<int, GunStats>()
        {
            {1, new GunStats(20, 30, 100)},
            {2, new GunStats(30, 35, 200)},
            {3, new GunStats(40, 40, 300)}
        };

            data["Sniper"] = new Dictionary<int, GunStats>()
        {
            {1, new GunStats(80, 5, 150)},
            {2, new GunStats(100, 5, 300)},
            {3, new GunStats(130, 5, 500)}
        };
        }

        public static GunStats GetStats(string type, int level)
        {
            return data[type][level];
        }

        public static int GetMaxLevel(string type)
        {
            return data[type].Count;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            GunData.Init();

            PlayerManager manager = new PlayerManager();

            Player p1 = new Player("001", "Minh");
            Player p2 = new Player("002", "An");

            manager.AddPlayer(p1);
            manager.AddPlayer(p2);

            manager.MakeFriends("001", "002");

            p1.AddGun("Rifle", 1);
            p1.AddGun("Sniper", 2);

            p1.UpgradeGun("Rifle");

            p1.ShowInfo();

            Console.ReadLine();
        }
    }
}
