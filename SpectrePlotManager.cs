using System;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using OxyPlot.WindowsForms;

public class PlotManager
{
    private PlotModel _model;
    private LineSeries _series;
    private PlotView _plotView;

    public PlotManager(PlotView plotView)
    {
        _plotView = plotView;
        SetupPlot();
    }

    private void SetupPlot()
    {
        _model = new PlotModel { Title = "FFT Spectrum" };

        _model.Axes.Add(new LogarithmicAxis
        {
            Position = AxisPosition.Bottom,
            Title = "Frequency (Hz)",
            Minimum = 20,
            Maximum = 20000

        });
        _model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = "Amplitude",
            Minimum = 0,
            Maximum = 1
        });

        _series = new LineSeries
        {
            StrokeThickness = 2,
            Color = OxyColors.SkyBlue
        };

        _model.Series.Add(_series);
        _plotView.Model = _model;
    }
    
    public void UpdateSpectrum(double[] spectrum)
    {
        _series.Points.Clear();

        for (int i = 0; i < spectrum.Length; i++)
        {
            _series.Points.Add(new DataPoint(i, spectrum[i]));
        }

        _plotView.InvalidatePlot(true);
    }
}