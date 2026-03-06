using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_Pattern
{
    public abstract class ShapeDecorator : IShape
    {
        public IShape shape;

        protected ShapeDecorator(IShape shape)
        {
            this.shape = shape;
        }

        public virtual void draw()
        {
            shape.draw();
        }
    }
}
