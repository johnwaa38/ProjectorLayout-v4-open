using System;
using System.Collections.Generic;

namespace ProjectorLayout.Calibration
{
    /// <summary>
    /// Maps four measured surface points to four projector pixel coordinates.
    /// Coordinates are double precision. Does not perform lens distortion correction.
    /// </summary>
    public static class PerspectiveCalibration
    {
        public readonly struct Point
        {
            public readonly double X, Y;
            public Point(double x, double y) { X = x; Y = y; }
        }

        public sealed class Mapping
        {
            private readonly double[] h;
            internal Mapping(double[] coefficients) { h = coefficients; }

            public Point Transform(Point p)
            {
                double w = h[6] * p.X + h[7] * p.Y + 1;
                if (Math.Abs(w) < 1e-12)
                    throw new InvalidOperationException("Point maps to infinity.");
                return new Point((h[0] * p.X + h[1] * p.Y + h[2]) / w,
                                 (h[3] * p.X + h[4] * p.Y + h[5]) / w);
            }
        }

        /// <summary>
        /// Four non-collinear source points and corresponding target points.
        /// Points must be ordered consistently (e.g. TL, TR, BR, BL).
        /// </summary>
        public static Mapping Fit(IReadOnlyList<Point> source, IReadOnlyList<Point> target)
        {
            if (source == null || target == null || source.Count != 4 || target.Count != 4)
                throw new ArgumentException("Exactly four point pairs are required.");
            var a = new double[8, 9];
            for (int i = 0; i < 4; i++)
            {
                double x = source[i].X, y = source[i].Y;
                double u = target[i].X, v = target[i].Y;
                if (!double.IsFinite(x) || !double.IsFinite(y) ||
                    !double.IsFinite(u) || !double.IsFinite(v))
                    throw new ArgumentException("Coordinates must be finite.");
                int r = i * 2;
                a[r, 0] = x; a[r, 1] = y; a[r, 2] = 1;
                a[r, 6] = -u * x; a[r, 7] = -u * y; a[r, 8] = u;
                a[r + 1, 3] = x; a[r + 1, 4] = y; a[r + 1, 5] = 1;
                a[r + 1, 6] = -v * x; a[r + 1, 7] = -v * y; a[r + 1, 8] = v;
            }

            // Gaussian elimination with partial pivoting.
            for (int col = 0; col < 8; col++)
            {
                int pivot = col;
                for (int row = col + 1; row < 8; row++)
                    if (Math.Abs(a[row, col]) > Math.Abs(a[pivot, col])) pivot = row;
                if (Math.Abs(a[pivot, col]) < 1e-12)
                    throw new ArgumentException("Degenerate or ill-conditioned calibration points.");
                for (int j = col; j <= 8; j++)
                {
                    double tmp = a[col, j];
                    a[col, j] = a[pivot, j];
                    a[pivot, j] = tmp;
                }
                double scale = a[col, col];
                for (int j = col; j <= 8; j++) a[col, j] /= scale;
                for (int row = 0; row < 8; row++)
                {
                    if (row == col) continue;
                    double factor = a[row, col];
                    for (int j = col; j <= 8; j++) a[row, j] -= factor * a[col, j];
                }
            }
            var h = new double[8];
            for (int i = 0; i < 8; i++) h[i] = a[i, 8];
            return new Mapping(h);
        }
    }
}
