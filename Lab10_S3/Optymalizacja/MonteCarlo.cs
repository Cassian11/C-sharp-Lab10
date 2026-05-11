using System;
using System.Threading.Tasks;

namespace Optymalizacja
{
    public static class MonteCarlo
    {
        public static async Task<(double x, double y, double fVal)> ZnajdzMinimumFunkcji2D(
            double minX, double maxX, double minY, double maxY, long liczbaIteracji, Func<double, double, double> f)
        {
            return await Task.Run(() =>
            {
                Random rand = new Random();
                double? bestX = null;
                double? bestY = null;
                double? minF = null;

                for (long i = 0; i < liczbaIteracji; i++)
                {
                    double x = rand.NextDouble() * (maxX - minX) + minX;
                    double y = rand.NextDouble() * (maxY - minY) + minY;
                    double currentF = f(x, y);

                    if (minF == null || currentF < minF)
                    {
                        minF = currentF;
                        bestX = x;
                        bestY = y;
                    }
                }
                return (bestX ?? 0, bestY ?? 0, minF ?? 0);
            });
        }

        public static async Task<(double x, double y, double fVal)> ZnajdzMinimumFunkcji2D_Parallel(
            double minX, double maxX, double minY, double maxY, long liczbaIteracji, Func<double, double, double> f)
        {
            return await Task.Run(() =>
            {
                object locker = new object();
                double? globalX = null;
                double? globalY = null;
                double? globalMinF = null;

                Parallel.For(0, liczbaIteracji,() => (LMin:(double?)null, LX: 0.0, LY: 0.0),
                    (i, state, local) =>
                    {
                        Random rand = new Random(Guid.NewGuid().GetHashCode());
                        double x = rand.NextDouble() * (maxX - minX) + minX;
                        double y = rand.NextDouble() * (maxY - minY) + minY;
                        double val = f(x, y);

                        if (local.LMin == null || val < local.LMin)
                        {
                            return (val, x, y);
                        }
                        return local;
                    },
                    (finalLocal) =>
                    {
                        lock (locker)
                        {
                            if (finalLocal.LMin != null)
                            {
                                if (globalMinF == null || finalLocal.LMin < globalMinF)
                                {
                                    globalMinF = finalLocal.LMin;
                                    globalX = finalLocal.LX;
                                    globalY = finalLocal.LY;
                                }
                            }
                        }
                    }
                );

                return (globalX ?? 0, globalY ?? 0, globalMinF ?? 0);
            });
        }
    }
}