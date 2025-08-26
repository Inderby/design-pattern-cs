using static System.Console;

namespace DesignPatterns
{
    public class Rectangle
    {
        // public int Width { get; set; }
        public virtual int Width{ get; set; }


        // public int Height { get; set; }
        public virtual int Height { get; set; }

        public Rectangle(int height, int width)
        {
            Height = height;
            Width = width;
        }

        public Rectangle()
        {

        }
        public override string ToString()
        {
            return $"{nameof(Width)} : {Width}, {nameof(Height)}: {Height}";
        }
    }

    public class Square : Rectangle
    {
        public override int Width
        {
            set { base.Width = base.Height = value; }
        }

        public override int Height
        {
            set { base.Width = base.Height = value; }
        }
    }

    public class Demo3
    {
        public static int Area(Rectangle r) => r.Width * r.Height;
        static void Main(string[] args)
        {
            Rectangle rc = new Rectangle();
            WriteLine($"{rc} has area {Area(rc)}");

            Rectangle sq = new Square();
            sq.Width = 4;
            WriteLine($"{sq} has area {Area(sq)}");
        }

    }
}