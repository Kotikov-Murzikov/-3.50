
Console.Write("Введите число от 1 до 12: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число от 1 до 59: ");
double x = Convert.ToDouble(Console.ReadLine());

double i;
i = 30 * 12 + 0.5 * x;
double h = Math.Round(i, 0);
double t;
t = 6 * x;
double z = Math.Round(t, 0);
double p;
p = z - h;
double k = Math.Round(p, 0);

double r;
r = (-k) % 360;
double m = Math.Round(r, 0);
double d;
d = m/5.5;
double a = Math.Round(d, 0);

double u;
u = (90 - k % 360 + 360 * 0.1)/5.5;
double q = Math.Round(u, 0);
double w;
w = (270 - k % 360 + 360 * 0.1)/5.5;
double j = Math.Round(w, 0);
double c;
c = Math.Min(q,j);
double f = Math.Round(c, 0);



if (y > -1 & y < 13 & x > -1 & x < 60)
{
    Console.WriteLine($"1: {a}. 2: {f}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}