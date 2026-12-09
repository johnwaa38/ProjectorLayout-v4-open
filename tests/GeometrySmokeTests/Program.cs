using ProjectorLayout.Calibration;
using ProjectorLayout.Geometry;
using P = ProjectorLayout.Calibration.PerspectiveCalibration.Point;

static void AssertNear(double actual, double expected, string label)
{
    if (Math.Abs(actual - expected) > 1e-6)
        throw new Exception($"{label}: expected {expected}, got {actual}");
}
var (width, height) = SheetLayout.Inches(48, 96);
AssertNear(width, 1219.2, "48 inches to mm");
AssertNear(height, 2438.4, "96 inches to mm");
var edges = SheetLayout.Perimeter(width, height);
if (edges.Count != 4) throw new Exception("Expected four edges.");

var surface = new [] { new P(0,0), new P(width,0), new P(width,height), new P(0,height) };
var projector = new [] { new P(100,200), new P(900,200), new P(900,600), new P(100,600) };
var mapping = PerspectiveCalibration.Fit(surface, projector);
var pixelEdges = ProjectionMapper.Map(edges, mapping);
AssertNear(pixelEdges[0].Start.X, 100, "Top left X");
AssertNear(pixelEdges[0].Start.Y, 200, "Top left Y");
AssertNear(pixelEdges[0].End.X, 900, "Top right X");
AssertNear(pixelEdges[1].End.Y, 600, "Bottom right Y");

var kerf = SheetLayout.VerticalKerf(width/2, height, 3.2);
var pixels = ProjectionMapper.Map(kerf, mapping);
if (pixels.Count != 2 || pixels[0].Start.X >= pixels[1].Start.X)
    throw new Exception("Kerf lines should be ordered left-to-right.");
Console.WriteLine("PASS: sheet dimensions, perimeter, mapping, and kerf.");
