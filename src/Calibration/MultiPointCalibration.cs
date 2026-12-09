using System;
using System.Collections.Generic;

namespace ProjectorLayout.Calibration
{
    /// <summary>
    /// Fits a projective transform from four or more measured point pairs.
    /// Eight markers provide redundancy and a measurable reprojection error.
    /// Coordinates should be scaled to comparable ranges for best precision.
    /// </summary>
    public static class MultiPointCalibration
    {
        public sealed class Result
        {
            public PerspectiveCalibration.Mapping Mapping { get; }
            public double RmsErrorPixels { get; }
            public double MaxErrorPixels { get; }
            internal Result(PerspectiveCalibration.Mapping mapping, double rms, double max)
            { Mapping = mapping; RmsErrorPixels = rms; MaxErrorPixels = max; }
        }

        public static Result Fit(
            IReadOnlyList<PerspectiveCalibration.Point> surface,
            IReadOnlyList<PerspectiveCalibration.Point> projector)
        {
            if (surface == null || projector == null ||
                surface.Count != projector.Count || surface.Count < 4)
                throw new ArgumentException("Four or more matching point pairs are required.");

            // Normalize both coordinate sets to reduce scale-related instability.
            var s = Normalize(surface, out double sx, out double sy, out double ss);
            var t = Normalize(projector, out double tx, out double ty, out double ts);
            var normal = new double[8, 9];
            for (int i = 0; i < s.Length; i++)
            {
                double x = s[i].X, y = s[i].Y, u = t[i].X, v = t[i].Y;
                Accumulate(normal, new[] { x, y, 1.0, 0, 0, 0, -u*x, -u*y }, u);
                Accumulate(normal, new[] { 0.0, 0, 0, x, y, 1.0, -v*x, -v*y }, v);
            }
            // Solve normal equations with partial pivoting.
            for (int col = 0; col < 8; col++)
            {
                int pivot = col;
                for (int r = col + 1; r < 8; r++)
                    if (Math.Abs(normal[r,col]) > Math.Abs(normal[pivot,col])) pivot = r;
                if (Math.Abs(normal[pivot,col]) < 1e-12)
                    throw new ArgumentException("Calibration markers are degenerate or poorly distributed.");
                for (int j = col; j <= 8; j++)
                { double temp = normal[col,j]; normal[col,j] = normal[pivot,j]; normal[pivot,j] = temp; }
                double divisor = normal[col,col];
                for (int j = col; j <= 8; j++) normal[col,j] /= divisor;
                for (int r = 0; r < 8; r++)
                {
                    if (r == col) continue;
                    double factor = normal[r,col];
                    for (int j = col; j <= 8; j++) normal[r,j] -= factor * normal[col,j];
                }
            }
            double[] h = new double[9];
            for (int i = 0; i < 8; i++) h[i] = normal[i,8];
            h[8] = 1;
            // H_original = T_target^-1 * H_normalized * T_source
            double[,] hn = { {h[0],h[1],h[2]}, {h[3],h[4],h[5]}, {h[6],h[7],h[8]} };
            double[,] sourceNorm = { {ss,0,-ss*sx}, {0,ss,-ss*sy}, {0,0,1} };
            double[,] targetInverse = { {1/ts,0,tx}, {0,1/ts,ty}, {0,0,1} };
            var original = Multiply(Multiply(targetInverse, hn), sourceNorm);
            double bottom = original[2,2];
            if (Math.Abs(bottom) < 1e-12) throw new ArgumentException("Unstable projective transform.");
            var coefficients = new[] {
                original[0,0]/bottom, original[0,1]/bottom, original[0,2]/bottom,
                original[1,0]/bottom, original[1,1]/bottom, original[1,2]/bottom,
                original[2,0]/bottom, original[2,1]/bottom
            };
            var mapping = new PerspectiveCalibration.Mapping(coefficients);
            double sum = 0, max = 0;
            for (int i = 0; i < surface.Count; i++)
            {
                var p = mapping.Transform(surface[i]);
                double dx = p.X - projector[i].X, dy = p.Y - projector[i].Y;
                double distance = Math.Sqrt(dx*dx + dy*dy);
                sum += distance*distance;
                max = Math.Max(max, distance);
            }
            return new Result(mapping, Math.Sqrt(sum/surface.Count), max);
        }

        private static PerspectiveCalibration.Point[] Normalize(
            IReadOnlyList<PerspectiveCalibration.Point> points,
            out double cx, out double cy, out double scale)
        {
            cx = 0; cy = 0;
            foreach (var p in points)
            {
                if (!double.IsFinite(p.X) || !double.IsFinite(p.Y))
                    throw new ArgumentException("Coordinates must be finite.");
                cx += p.X; cy += p.Y;
            }
            cx /= points.Count; cy /= points.Count;
            double distance = 0;
            foreach (var p in points)
                distance += Math.Sqrt((p.X-cx)*(p.X-cx) + (p.Y-cy)*(p.Y-cy));
            distance /= points.Count;
            if (distance < 1e-12) throw new ArgumentException("Points are coincident.");
            scale = Math.Sqrt(2)/distance;
            var output = new PerspectiveCalibration.Point[points.Count];
            for (int i = 0; i < points.Count; i++)
                output[i] = new PerspectiveCalibration.Point(
                    (points[i].X-cx)*scale, (points[i].Y-cy)*scale);
            return output;
        }

        private static void Accumulate(double[,] a, double[] row, double target)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++) a[i,j] += row[i]*row[j];
                a[i,8] += row[i]*target;
            }
        }

        private static double[,] Multiply(double[,] a, double[,] b)
        {
            var result = new double[3,3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    for (int k = 0; k < 3; k++) result[i,j] += a[i,k]*b[k,j];
            return result;
        }
    }
}
