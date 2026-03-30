using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap30._3
{
    internal class GunStats
    {
        public int Damege;
        public int Ammo;
        public int UpgradeCost;

        public GunStats(int damage, int ammo, int cost) 
        {
            Damege = damage;
            Ammo = ammo;    
            UpgradeCost = cost;
        }

        public string Damage { get; internal set; }
    }
}
