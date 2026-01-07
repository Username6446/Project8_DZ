using System;

namespace Project8_DZ
{
    abstract class GeometricFigure
    {
        protected GeometricFigure() { }
        public abstract double GetArea();
        public abstract double GetPerimetr();
    }

    class Triangle : GeometricFigure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle()
        {
            SideA = 3.0;
            SideB = 4.0;
            SideC = 5.0;
        }

        public Triangle(double SideA, double SideB, double SideC)
        {
            this.SideA = SideA;
            this.SideB = SideB;
            this.SideC = SideC;
        }

        public override double GetArea()
        {
            double p = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }

        public override double GetPerimetr()
        {
            return SideA + SideB + SideC;
        }

        public override string ToString()
        {
            return $"Triangle (SideA: {SideA}, SideB: {SideB}, SideC: {SideC})";
        }
    }

    class Square : GeometricFigure
    {
        public double Side { get; set; }

        public Square()
        {
            Side = 1.0;
        }

        public Square(double Side)
        {
            this.Side = Side;
        }

        public override double GetArea()
        {
            return Side * Side;
        }

        public override double GetPerimetr()
        {
            return Side * 4;
        }

        public override string ToString()
        {
            return $"Square (Side: {Side})";
        }
    }

    class Diamond : GeometricFigure
    {
        public double Side { get; set; }
        public double Height { get; set; }

        public Diamond()
        {
            Side = 5.0;
            Height = 4.0;
        }

        public Diamond(double Side, double Height)
        {
            this.Side = Side;
            this.Height = Height;
        }

        public override double GetArea()
        {
            return Side * Height;
        }

        public override double GetPerimetr()
        {
            return Side * 4;
        }

        public override string ToString()
        {
            return $"Diamond (Side: {Side}, Height: {Height})";
        }
    }

    class Rectangle : GeometricFigure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }

        public Rectangle()
        {
            SideA = 2.0;
            SideB = 1.0;
        }

        public Rectangle(double SideA, double SideB)
        {
            this.SideA = SideA;
            this.SideB = SideB;
        }

        public override double GetArea()
        {
            return SideA * SideB;
        }

        public override double GetPerimetr()
        {
            return (SideA + SideB) * 2;
        }

        public override string ToString()
        {
            return $"Rectangle (SideA: {SideA}, SideB: {SideB})";
        }
    }

    class Parallelogram : GeometricFigure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double Height { get; set; }

        public Parallelogram()
        {
            SideA = 10.0;
            SideB = 6.0;
            Height = 5.0;
        }

        public Parallelogram(double SideA, double SideB, double Height)
        {
            this.SideA = SideA;
            this.SideB = SideB;
            this.Height = Height;
        }

        public override double GetArea()
        {
            return SideA * Height;
        }

        public override double GetPerimetr()
        {
            return 2 * (SideA + SideB);
        }

        public override string ToString()
        {
            return $"Parallelogram (SideA: {SideA}, SideB: {SideB}, Height: {Height})";
        }
    }

    class Trapezoid : GeometricFigure
    {
        public double BaseA { get; set; }
        public double BaseB { get; set; }
        public double SideC { get; set; }
        public double SideD { get; set; }
        public double Height { get; set; }

        public Trapezoid()
        {
            BaseA = 10.0;
            BaseB = 4.0;
            SideC = 5.0;
            SideD = 5.0;
            Height = 4.0;
        }

        public Trapezoid(double BaseA, double BaseB, double SideC, double SideD, double Height)
        {
            this.BaseA = BaseA;
            this.BaseB = BaseB;
            this.SideC = SideC;
            this.SideD = SideD;
            this.Height = Height;
        }

        public override double GetArea()
        {
            return 0.5 * (BaseA + BaseB) * Height;
        }

        public override double GetPerimetr()
        {
            return BaseA + BaseB + SideC + SideD;
        }

        public override string ToString()
        {
            return $"Trapezoid (Bases: {BaseA}, {BaseB}; Sides: {SideC}, {SideD}; Height: {Height})";
        }
    }

    class Circle : GeometricFigure
    {
        public double Radius { get; set; }

        public Circle()
        {
            Radius = 1.0;
        }

        public Circle(double Radius)
        {
            this.Radius = Radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double GetPerimetr()
        {
            return 2 * Math.PI * Radius;
        }

        public override string ToString()
        {
            return $"Circle (Radius: {Radius})";
        }
    }

    class Ellipse : GeometricFigure
    {
        public double SemiAxisA { get; set; }
        public double SemiAxisB { get; set; }

        public Ellipse()
        {
            SemiAxisA = 2.0;
            SemiAxisB = 1.0;
        }

        public Ellipse(double SemiAxisA, double SemiAxisB)
        {
            this.SemiAxisA = SemiAxisA;
            this.SemiAxisB = SemiAxisB;
        }

        public override double GetArea()
        {
            return Math.PI * SemiAxisA * SemiAxisB;
        }

        public override double GetPerimetr()
        {
            return 2 * Math.PI * Math.Sqrt((SemiAxisA * SemiAxisA + SemiAxisB * SemiAxisB) / 2);
        }

        public override string ToString()
        {
            return $"Ellipse (SemiAxisA: {SemiAxisA}, SemiAxisB: {SemiAxisB})";
        }
    }

    class AllFigures
    {
        GeometricFigure[] figures;

        public AllFigures(params GeometricFigure[] figures)
        {
            this.figures = figures;
        }

        public void Print()
        {
            foreach (var figure in figures)
            {
                Console.WriteLine(figure.ToString());
                Console.WriteLine($"Area: {figure.GetArea():F2}");
                Console.WriteLine($"Perimeter: {figure.GetPerimetr():F2}");
                Console.WriteLine(new string('-', 30)); // знайшов новий спосіб спосіб 
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Triangle triangle = new Triangle();
            Square square = new Square();
            Diamond diamond = new Diamond();
            Rectangle rectangle = new Rectangle();
            Parallelogram parallelogram = new Parallelogram();
            Trapezoid trapezoid = new Trapezoid();
            Circle circle = new Circle();
            Ellipse ellipse = new Ellipse();

            AllFigures myFigures = new AllFigures(
                triangle, square, diamond, rectangle,
                parallelogram, trapezoid, circle, ellipse
            );

            Console.WriteLine("=== Results ===\n");
            myFigures.Print();

        }
    }
}