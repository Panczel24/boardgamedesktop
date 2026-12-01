using System;
using System.Collections.Generic;
using System.Text;

namespace boardgamedesktop
{
    internal class BoardGame
    {
        private int id;
        private string name;
        private string category;
        private int players;

        public BoardGame(int id, string name, string category, int players)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.players = players;
        }

        public int Id { get => id; }
        public string Name { get => name; }
        public string Category { get => category;  }
        public int Players { get => players; }

        public override string ToString()
        {
            return $"{id} - {name} - {category} - {players}";
        }

    }
}
