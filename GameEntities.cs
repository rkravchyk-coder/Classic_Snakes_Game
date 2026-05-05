using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Classic_Snakes_Game
{
    public class SnakeSegment : GameObject
    {
        public bool IsHead { get; set; }

        public SnakeSegment(int x, int y, bool isHead = false) : base(x, y)
        {
            IsHead = isHead;
        }

        public override void Draw(Graphics g, int size)
        {
            Brush color = IsHead ? Brushes.Black : Brushes.DarkGreen;
            g.FillRectangle(color, X * size, Y * size, size, size);
        }
    }

    public class Food : GameObject
    {
        public Food(int x, int y) : base(x, y) { }

        public override void Draw(Graphics g, int size)
        {
            g.FillEllipse(Brushes.DarkRed, X * size, Y * size, size, size);
        }
    }
}