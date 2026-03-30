using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap30._3
{
    internal class PlayerManager
    {
        public Dictionary<string, Player> players = new Dictionary<string, Player>();

        public void AddPlayer(Player p)
        {
            players[p.Id] = p;
        }

        public Player FindPlayer(string id)
        {
            if (players.ContainsKey(id))
                return players[id];
            return null;
        }

        public void MakeFriends(string id1, string id2)
        {
            var p1 = FindPlayer(id1);
            var p2 = FindPlayer(id2);

            if (p1 != null && p2 != null)
            {
                p1.AddFriend(p2);
                p2.AddFriend(p1);
            }
        }
    }
}
