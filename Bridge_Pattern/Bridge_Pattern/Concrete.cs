using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_Pattern
{
    public class RedCircle : DrawAPI
    {
        public void drawCircle(int x, int y, int radius)
        {
            Console.WriteLine("Drawing Circle [Color: Red, x: " + x + ", y: " + y + ", radius: " + radius + "]");
        }
    }

    public class GreenCircle : DrawAPI
    {
        public void drawCircle(int x, int y, int radius)
        {
            Console.WriteLine("Drawing Circle [Color: Green, x: " + x + ", y: " + y + ", radius: " + radius + "]");
        }
    }
}
