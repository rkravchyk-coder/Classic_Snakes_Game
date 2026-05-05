using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Classic_Snakes_Game
{
    public abstract class GameObject
    {
        public int X { get; set; }
        public int Y { get; set; }

        protected GameObject(int x, int y)
        {
            X = x;
            Y = y;
        }

        public abstract void Draw(Graphics g, int size);
    }
}