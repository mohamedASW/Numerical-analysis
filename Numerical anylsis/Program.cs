using org.mariuszgromada.math.mxparser;
License.iConfirmNonCommercialUse("numerical anylsis");
Console.Write("Enter differential equation (dy/dx = ...): ");
string input = Console.ReadLine()!;

// Extract the expression after '='
string formula = input.Split('=')[1].Trim();

Console.Write("Enter x0: ");
double x0 = double.Parse(Console.ReadLine()!);

Console.Write("Enter y0: ");
double y0 = double.Parse(Console.ReadLine()!);

Console.Write("Enter step size h: ");
double h = double.Parse(Console.ReadLine()!);

Console.Write("Enter xmax: ");
double xmax = double.Parse(Console.ReadLine()!);
ODESolver.Euler(formula, x0, y0, h, xmax);
ODESolver.ImprovedEuler(formula, x0, y0, h, xmax);
ODESolver.ModifedEuler(formula, x0, y0, h, xmax);
Console.ReadKey();
static class ODESolver
{
    private static double f(string formula, double x, double y)
    {

        var arg1 = new Argument("x", x);
        var arg2 = new Argument("y", y);
        var expr = new Expression(formula, arg1, arg2);
        return expr.calculate();
    }
    static public void Euler(string formula, double x0, double y0, double h, double xmax)
    {
        Console.WriteLine("\nx\tEuler");
        double x = x0;
        double yE = y0;
        while (x <= xmax + 1e-9)
        {
            Console.WriteLine($"{x:G2}\t{yE:G6}");
            yE = yE + h * f(formula, x, yE);
            x = x + h;
        }

    }
    static public void ImprovedEuler(string formula, double x0, double y0, double h, double xmax)
    {
        double x = x0;
        double yI = y0;
        double yhelper;
       Console.WriteLine("\nx\tImproved Euler");
        while (x <= xmax + 1e-9)
        {
            Console.WriteLine($"{x:G2}\t{yI:G6}");
            double K = f(formula, x, yI);
            yhelper = f(formula,x + h, yI + h * K);
            yI = yI+h/2*(K+yhelper);
            x = x + h;

        }
    }
    static public void ModifedEuler(string formula, double x0, double y0, double h, double xmax)
    {
        double x = x0;
        double yM = y0;
        double yhelper;
       Console.WriteLine("\nx\tModifed Euler");
        while (x <= xmax + 1e-9)
        {
            Console.WriteLine($"{x:G2}\t{yM:G6}");
           
            yhelper = yM+h/2*f(formula,x, yM);
            yM = yM + h*f(formula,x + h / 2.0, yhelper);
            x = x + h;

        }
    }

}
