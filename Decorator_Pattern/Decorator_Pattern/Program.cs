using Decorator_Pattern;

class Program
{
   static void Main(string[] args)
    {
        IShape shapeCircle = new Circle();
        IShape shapeRectangle = new Rectangle();

        shapeCircle = new RedShapeDecorator(shapeCircle);

        RedShapeDecorator redShape = new RedShapeDecorator(shapeCircle);

        shapeCircle.draw();
        redShape.draw();
        redShape.setBedBorder();

    }
}