using System.ComponentModel;
using System.Collections.Generic;

namespace Test2;

public class Stock : INotifyPropertyChanged
{
    private string _symbol = string.Empty;
    public List<double> PriceHistory { get; set; } = new List<double>();
    public string Symbol
    {
        get { return _symbol; }
        set
        {
            if (_symbol != value)
            {
                _symbol = value;
                OnPropertyChanged(nameof(Symbol));
            }
        }
    }

    private decimal _price;
    public decimal Price
    {
        get { return _price; }
        set
        {
            if (_price != value)
            {
                _price = value;
                OnPropertyChanged(nameof(Price));
            }
        }
    }

    private decimal _change;
    public decimal Change
    {
        get { return _change; }
        set
        {
            if (_change != value)
            {
                _change = value;
                OnPropertyChanged(nameof(Change));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}