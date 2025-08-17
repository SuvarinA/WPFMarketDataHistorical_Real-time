using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace Test2;

public class MarketDataViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Stock> MarketData { get; set; }

    private Stock? _selectedStock;
    public Stock? SelectedStock
    {
        get { return _selectedStock; }
        set
        {
            if (_selectedStock != value)
            {
                _selectedStock = value;
                // You can add logic here if needed, like loading more data for the graph
                OnPropertyChanged(nameof(SelectedStock));
                OnPropertyChanged(nameof(HistoricalDataSeries));
            }
        }
    }

    // public ISeries[] HistoricalDataSeries { get; set; }
        public ISeries[] HistoricalDataSeries => new ISeries[]
    {
        new LineSeries<double>
        {
            Values = SelectedStock?.PriceHistory?.ToArray() ?? new double[] { 100, 101, 102, 103, 104, 105 },
            Fill = null,
            GeometrySize = 8,
            Name = SelectedStock?.Symbol ?? "Sample Data"
        }
    };
    public Axis[] XAxes { get; set; }
    public Axis[] YAxes { get; set; }

    public MarketDataViewModel()
    {
        MarketData = new ObservableCollection<Stock>();
        LoadSampleData();

        // Configure axes
        XAxes = new Axis[] { new Axis { Name = "Time" } };
        YAxes = new Axis[] { new Axis { Name = "Price" } };

        // Configure series data here
    }

    private void LoadSampleData()
    {
        // Add some initial sample data
        MarketData.Add(new Stock { Symbol = "AAPL", Price = 231.25m, Change = 1.50m,
            PriceHistory = new List<double> { 231.25, 231.26, 231.27, 231.20, 231.21, 231.22 }
        });
        MarketData.Add(new Stock { Symbol = "GOOG", Price = 125.75m, Change = -0.80m,
            PriceHistory = new List<double> { 120, 121, 122, 123, 124, 125.75 }
        });
        MarketData.Add(new Stock { Symbol = "MSFT", Price = 345.10m, Change = 2.25m,
            PriceHistory = new List<double> { 340, 341, 342, 343, 344, 345.10 }
        });
        MarketData.Add(new Stock { Symbol = "TSLA", Price = 420.50m, Change = 1.20m,
            PriceHistory = new List<double> { 410, 411, 412, 413, 414, 415.50 }
        });
        MarketData.Add(new Stock { Symbol = "VODP", Price = 520.50m, Change = 5.00m,
            PriceHistory = new List<double> { 510, 511, 512, 513, 514, 515.50 }
        });
    }

    // You can also add methods to simulate real-time updates
    public async Task SimulateUpdates()
    {
        var random = new Random();
        while (true)
        {
            await Task.Delay(1000); // Wait for 1 second

            // Pick a random stock and update its price and change
            if (MarketData.Count > 0)
            {
                var stock = MarketData[random.Next(MarketData.Count)];
                stock.Price += (decimal)random.NextDouble() * 2 - 1; // Change by a small random value
                stock.Change = stock.Price - (decimal)random.NextDouble() * 10;
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}

