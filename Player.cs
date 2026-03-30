using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap30._3
{
    internal class Player
    {
        public string Id;
        public string Username;
        public List<Player> Friends = new List<Player>();
        public List<GunInstance> Inventory = new List<GunInstance>();

        public Player(string id, string username)
        {
            Id = id;
            Username = username;
        }

        public void AddFriend(Player other)
        {
            if (!Friends.Contains(other))
                Friends.Add(other);
        }

        public void AddGun(string type, int level)
        {
            Inventory.Add(new GunInstance(type, level));
        }
        public void UpgradeGun(string type)
        {
            foreach (var gun in Inventory)
            {
                if (gun.Type == type)
                {
                    int maxLv = GunData.GetMaxLevel(type);

                    if (gun.Level >= maxLv)
                    {
                        Console.WriteLine("Gun  max level!");
                        return;
                    }

                    gun.Level++;
                    Console.WriteLine("Upgrade thanh cong!");
                    return;
                }
            }

            Console.WriteLine("Khong co sung!");
        }

        public void ShowInfo()
        {
            Console.WriteLine("\n=== Player: " + Username + " ===");

            Console.WriteLine("Friends:");
            foreach (var f in Friends)
            {
                Console.WriteLine("- " + f.Username);
            }

            Console.WriteLine("Inventory:");
            foreach (var gun in Inventory)
            {
                var stats = GunData.GetStats(gun.Type, gun.Level);

                Console.WriteLine(
                    gun.Type + " Lv." + gun.Level +
                    " | DMG: " + stats.Damage +
                    " | Ammo: " + stats.Ammo
                );
            }
        }
    }
}
