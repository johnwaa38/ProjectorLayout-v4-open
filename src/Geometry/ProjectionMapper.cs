using System;
using System.Collections.Generic;
using ProjectorLayout.Calibration;

namespace ProjectorLayout.Geometry
{
    public readonly record struct PixelPoint(double X, double Y);
    public readonly record struct PixelSegment(PixelPoint Start, PixelPoint End);

    /// <summary>
    /// Converts physical sheet cut lines in millimeters to projector pixels
    /// using a previously fitted surface-to-projector calibration.
    /// Does not compensate for lens distortion or uneven surfaces.
    /// </summary>
    public static class ProjectionMapper
    {
        public static PixelPoint Map(PointMm point, PerspectiveCalibration.Mapping mapping)
        {
            if (mapping == null) throw new ArgumentNullException(nameof(mapping));
            if (!double.IsFinite(point.X) || !double.IsFinite(point.Y))
                throw new ArgumentException("Point must be finite.", nameof(point));
            var p = mapping.Transform(new PerspectiveCalibration.Point(point.X, point.Y));
            if (!double.IsFinite(p.X) || !double.IsFinite(p.Y))
                throw new InvalidOperationException("Calibration produced a non-finite pixel.");
            return new PixelPoint(p.X, p.Y);
        }

        /// <summary>
        /// Projectively transforms straight line segments. A homography preserves
        /// straight lines on a planar surface. Coordinates are not screen-clipped.
        /// </summary>
        public static IReadOnlyList<PixelSegment> Map(
            IReadOnlyList<SegmentMm> segments,
            PerspectiveCalibration.Mapping mapping)
        {
            if (segments == null) throw new ArgumentNullException(nameof(segments));
            if (mapping == null) throw new ArgumentNullException(nameof(mapping));
            var result = new List<PixelSegment>(segments.Count);
            foreach (var segment in segments)
                result.Add(new PixelSegment(Map(segment.Start, mapping),
                                            Map(segment.End, mapping)));
            return result;
        }
    }
}
