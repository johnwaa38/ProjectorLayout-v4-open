using System;
using ProjectorLayout.Calibration;
using P = ProjectorLayout.Calibration.PerspectiveCalibration.Point;

static void Near(double actual, double expected, double tolerance, string label)
{
    if (Math.Abs(actual - expected) > tolerance)
        throw new Exception($"{label}: expected {expected}, got {actual}");
}

static void Verify(string name, Action test)
{
    test();
    Console.WriteLine($"PASS: {name}");
}

P[] source = {
    new(0,0), new(100,0), new(100,60), new(0,60),
    new(50,0), new(100,30), new(50,60), new(0,30)
};

Verify("four-point affine mapping", () => {
    P[] target = { new(10,20), new(210,20), new(210,140), new(10,140) };
    var fit = PerspectiveCalibration.Fit(source[..4], target);
    var result = fit.Transform(new P(25,15));
    Near(result.X,60,1e-7,"X");
    Near(result.Y,50,1e-7,"Y");
});

Verify("eight-point perspective mapping", () => {
    // Synthetic projective transform, independently computed.
    P Warp(P p) {
        double d = 1 + .001*p.X + .002*p.Y;
        return new P((2*p.X + .1*p.Y + 30)/d, (.2*p.X + 1.8*p.Y + 12)/d);
    }
    P[] target = Array.ConvertAll(source, Warp);
    var fit = MultiPointCalibration.Fit(source, target);
    Near(fit.RmsErrorPixels,0,1e-6,"RMS");
    Near(fit.MaxErrorPixels,0,1e-6,"Maximum error");
    var actual = fit.Mapping.Transform(new P(30,25));
    var expected = Warp(new P(30,25));
    Near(actual.X,expected.X,1e-6,"X");
    Near(actual.Y,expected.Y,1e-6,"Y");
});

Verify("degenerate points rejected", () => {
    P[] invalid = { new(0,0),new(1,0),new(2,0),new(3,0) };
    try {
        PerspectiveCalibration.Fit(invalid, invalid);
        throw new Exception("Expected an exception for collinear markers.");
    } catch (ArgumentException) { }
});

Console.WriteLine("All calibration smoke tests passed.");
