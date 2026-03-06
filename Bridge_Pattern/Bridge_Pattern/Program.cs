using Bridge_Pattern;

class Program
{
    static void Main(string[] args)
    {
        Shape redCircle = new Circle(5, 10, 20, new RedCircle());
        Shape greenCircle = new Circle(5, 10, 20, new GreenCircle());

        redCircle.Draw();
        greenCircle.Draw();

        Console.ReadLine();
    }
}