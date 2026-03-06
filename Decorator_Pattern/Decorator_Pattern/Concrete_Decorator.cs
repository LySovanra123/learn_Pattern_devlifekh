using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_Pattern
{
    public class RedShapeDecorator : ShapeDecorator
    {
        public RedShapeDecorator(IShape shape) : base(shape)
        {
        }

        public override void draw()
        {
            base.draw();
        }

        public void setBedBorder()
        {
            Console.WriteLine("have border red");
        }
    }
}
