namespace AljabarLibraries
{
    public class PersamaanAljabar
    {
        // mencari akar persamaan kuadrat
        public static double[] AkarPersamaanKuadrat(double[] persamaan)
        {
            double a = persamaan[0];
            double b = persamaan[1];
            double c = persamaan[2];

            double diskriminan = Math.Sqrt((b * b) - (4 * a * c));

            double x1 = (-b + diskriminan) / (2 * a);
            double x2 = (-b - diskriminan) / (2 * a);

            return new double[] { x1, x2 };
        }

        // mendapatkan hasil kuadrat (a+b)^2
        public static double[] HasilKuadrat(double[] persamaan)
        {
            double a = persamaan[0];
            double b = persamaan[1];

            // rumus: a^2 + 2ab + b^2
            double hasilA2 = a * a;
            double hasil2AB = 2 * a * b;
            double hasilB2 = b * b;

            return new double[] { hasilA2, hasil2AB, hasilB2 };
        }
    }
}