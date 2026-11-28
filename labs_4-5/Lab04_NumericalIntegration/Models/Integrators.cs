namespace NumericalIntegration.Models;
public interface IIntegrator
{
    string Name { get; }
    double Integrate(Func<double, double> f, double a, double b, int intervals);
}
public sealed class RectangleIntegrator : IIntegrator
{
    public string Name => "Середні прямокутники";
    public double Integrate(Func<double, double> f, double a, double b, int intervals)
    {
        if (intervals < 1) throw new ArgumentOutOfRangeException(nameof(intervals));
        double h = (b - a) / intervals;
        double sum = 0;
        for (int i = 0; i < intervals; i++) sum += f(a + (i + 0.5) * h);
        return sum * h;
    }
}
public sealed class TrapezoidIntegrator : IIntegrator
{
    public string Name => "Трапеції";
    public double Integrate(Func<double, double> f, double a, double b, int intervals)
    {
        if (intervals < 1) throw new ArgumentOutOfRangeException(nameof(intervals));
        double h = (b - a) / intervals;
        double sum = (f(a) + f(b)) / 2;
        for (int i = 1; i < intervals; i++) sum += f(a + i * h);
        return sum * h;
    }
}
public sealed class SimpsonIntegrator : IIntegrator
{
    public string Name => "Сімпсон";
    public double Integrate(Func<double, double> f, double a, double b, int intervals)
    {
        if (intervals < 2 || intervals % 2 != 0) throw new ArgumentException("Для Сімпсона n має бути парним і не меншим за 2.");
        double h = (b - a) / intervals;
        double sum = f(a) + f(b);
        for (int i = 1; i < intervals; i++) sum += (i % 2 == 0 ? 2 : 4) * f(a + i * h);
        return h * sum / 3;
    }
}
public sealed record FunctionOption(string Name, Func<double, double> Function, Func<double, double> Primitive)
{
    public double Exact(double a, double b) => Primitive(b) - Primitive(a);
}
public sealed record IntegrationResult(string Method, double Value, double AbsoluteError, string RelativeError);
