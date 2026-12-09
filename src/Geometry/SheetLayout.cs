using System;
using System.Collections.Generic;

namespace ProjectorLayout.Geometry
{
    /// <summary>Physical sheet coordinates in millimeters. Origin at top-left.</summary>
    public readonly record struct PointMm(double X, double Y);
    public readonly record struct SegmentMm(PointMm Start, PointMm End);

    public static class SheetLayout
    {
        public const double MillimetersPerInch = 25.4;

        public static (double Width, double Height) Inches(double width, double height)
        {
            if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Sheet dimensions must be positive finite values.");
            return (width * MillimetersPerInch, height * MillimetersPerInch);
        }

        /// <summary>
        /// Returns the four perimeter edges for a sheet, optionally rotated 90 degrees.
        /// This does not apply projector calibration; coordinates are physical millimeters.
        /// </summary>
        public static IReadOnlyList<SegmentMm> Perimeter(double widthMm, double heightMm, bool rotate90 = false)
        {
            if (!double.IsFinite(widthMm) || !double.IsFinite(heightMm) || widthMm <= 0 || heightMm <= 0)
                throw new ArgumentOutOfRangeException(nameof(widthMm), "Sheet dimensions must be positive finite values.");
            if (rotate90) (widthMm, heightMm) = (heightMm, widthMm);
            var a = new PointMm(0, 0);
            var b = new PointMm(widthMm, 0);
            var c = new PointMm(widthMm, heightMm);
            var d = new PointMm(0, heightMm);
            return new[] { new SegmentMm(a,b), new SegmentMm(b,c), new SegmentMm(c,d), new SegmentMm(d,a) };
        }

        /// <summary>
        /// Returns two cut-edge lines for a vertical strip with a specified saw kerf.
        /// The centerline is at xMm; material removed lies between the lines.
        /// </summary>
        public static IReadOnlyList<SegmentMm> VerticalKerf(double xMm, double sheetHeightMm, double kerfMm)
        {
            if (!double.IsFinite(xMm) || !double.IsFinite(sheetHeightMm) || !double.IsFinite(kerfMm)
                || sheetHeightMm <= 0 || kerfMm < 0 || xMm < kerfMm/2)
                throw new ArgumentOutOfRangeException(nameof(xMm), "Invalid cut or kerf geometry.");
            double left = xMm - kerfMm/2, right = xMm + kerfMm/2;
            return new[] {
                new SegmentMm(new PointMm(left,0),new PointMm(left,sheetHeightMm)),
                new SegmentMm(new PointMm(right,0),new PointMm(right,sheetHeightMm))
            };
        }
    }
}
