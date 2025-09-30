using System;
using System.Text;

public struct Point2D<T> where T : struct, IConvertible
{
    public T X { get; }
    public T Y { get; }

    public Point2D(T x, T y)
    {
        X = x;
        Y = y;
    }

    public override string ToString() => $"({X}, {Y})";
}

public class TLine2D<T> where T : struct, IConvertible
{
    public T A { get; set; }
    public T B { get; set; }
    public T C { get; set; }

    private const double EPS = 1e-9;

    public TLine2D() { A = default; B = default; C = default; }
    public TLine2D(T a, T b, T c) { A = a; B = b; C = c; }
    public TLine2D(TLine2D<T> other) { A = other.A; B = other.B; C = other.C; }

    public void ReadFromConsole()
    {
        Console.Write("Введіть A: "); A = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
        Console.Write("Введіть B: "); B = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
        Console.Write("Введіть C: "); C = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
    }

    private static double ToDouble(T value) => Convert.ToDouble(value);

    public override string ToString() => $"{A}*x + {B}*y + {C} = 0";

    public bool ContainsPoint(T x, T y)
    {
        double res = ToDouble(A) * ToDouble(x) + ToDouble(B) * ToDouble(y) + ToDouble(C);
        return Math.Abs(res) < EPS;
    }

    public (bool hasIntersection, bool coincident, Point2D<double> point) Intersect(TLine2D<T> other)
    {
        double a1 = ToDouble(A), b1 = ToDouble(B), c1 = ToDouble(C);
        double a2 = ToDouble(other.A), b2 = ToDouble(other.B), c2 = ToDouble(other.C);

        double det = a1 * b2 - a2 * b1;
        if (Math.Abs(det) > EPS)
        {
            double x = (b1 * c2 - b2 * c1) / det;
            double y = (a2 * c1 - a1 * c2) / det;
            return (true, false, new Point2D<double>(x, y));
        }
        else
        {
            // Перевірка співпадіння
            bool coincident = Math.Abs(a1 * c2 - a2 * c1) < EPS &&
                              Math.Abs(b1 * c2 - b2 * c1) < EPS;
            return (false, coincident, new Point2D<double>(0, 0));
        }
    }

    public static TLine2D<T> operator +(TLine2D<T> l1, TLine2D<T> l2)
        => new TLine2D<T>(
            (T)Convert.ChangeType(ToDouble(l1.A) + ToDouble(l2.A), typeof(T)),
            (T)Convert.ChangeType(ToDouble(l1.B) + ToDouble(l2.B), typeof(T)),
            (T)Convert.ChangeType(ToDouble(l1.C) + ToDouble(l2.C), typeof(T))
        );

    public static TLine2D<T> operator -(TLine2D<T> l1, TLine2D<T> l2)
        => new TLine2D<T>(
            (T)Convert.ChangeType(ToDouble(l1.A) - ToDouble(l2.A), typeof(T)),
            (T)Convert.ChangeType(ToDouble(l1.B) - ToDouble(l2.B), typeof(T)),
            (T)Convert.ChangeType(ToDouble(l1.C) - ToDouble(l2.C), typeof(T))
        );
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Перевірка узагальненого класу TLine2D<T> ===");
        Console.WriteLine("Введіть коефіцієнти першої прямої:");
        TLine2D<double> l1 = new TLine2D<double>();
        l1.ReadFromConsole();

        Console.WriteLine("Введіть коефіцієнти другої прямої:");
        TLine2D<double> l2 = new TLine2D<double>();
        l2.ReadFromConsole();

        Console.WriteLine($"Перша пряма: {l1}");
        Console.WriteLine($"Друга пряма: {l2}");

        var res = l1.Intersect(l2);
        if (res.hasIntersection) Console.WriteLine($"Точка перетину: {res.point}");
        else if (res.coincident) Console.WriteLine("Прямі співпадають");
        else Console.WriteLine("Прямі паралельні");

        Console.WriteLine("Введіть координати точки:");
        Console.Write("X: "); double x = double.Parse(Console.ReadLine());
        Console.Write("Y: "); double y = double.Parse(Console.ReadLine());
        Console.WriteLine($"Точка ({x}, {y}) належить першій прямій? {l1.ContainsPoint(x, y)}");
        Console.WriteLine($"Точка ({x}, {y}) належить другій прямій? {l2.ContainsPoint(x, y)}");

        TLine2D<double> sum = l1 + l2;
        TLine2D<double> diff = l1 - l2;
        Console.WriteLine($"Сума прямих: {sum}");
        Console.WriteLine($"Різниця прямих: {diff}");
    }
}
