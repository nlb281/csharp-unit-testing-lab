using System;
using System.Collections.ObjectModel;
using System.Linq;
using UnitTests_1.Models;
using UnitTests_1.Views;

namespace UnitTests_1.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<string> Clients { get; } = new()
    {
        "Клиент 1",
        "Клиент 2",
        "Клиент 3"
    };

    private string? _name;
    public string? Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }
    
    public ObservableCollection<string> Rooms { get; } = new()
    {
        "101", "102", "103", "201", "202"
    };

    private string? _roomNumber;
    public string? RoomNumber
    {
        get => _roomNumber;
        set => SetProperty(ref _roomNumber, value);
    }
    
    private DateTime? _startDate;
    public DateTime? StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    private DateTime? _endDate;
    public DateTime? EndDate
    {
        get => _endDate;
        set => SetProperty(ref _endDate, value);
    }
    
    private string? _passportSeriesNumber;
    public string? PassportSeriesNumber
    {
        get => _passportSeriesNumber;
        set => SetProperty(ref _passportSeriesNumber, value);
    }

    private string? _passportNumber;
    public string? PassportNumber
    {
        get => _passportNumber;
        set => SetProperty(ref _passportNumber, value);
    }
    
    private string? _price;
    public string? Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public int CheckData(string? name,
        string? roomNumber,
        DateTime? startDate,
        DateTime? endDate,
        string? passportSeriesNumber,
        string? passportNumber,
        string? price)
    {
        if (string.IsNullOrWhiteSpace(name))
            return 1;

        if (string.IsNullOrWhiteSpace(roomNumber))
            return 2;

        if (startDate == null || endDate == null)
            return 3;

        if (endDate < startDate)
            return 4;

        if (string.IsNullOrWhiteSpace(passportSeriesNumber) ||
            passportSeriesNumber.Length != 4 ||
            !passportSeriesNumber.All(char.IsDigit))
            return 5;

        if (string.IsNullOrWhiteSpace(passportNumber) ||
            passportNumber.Length != 6 ||
            !passportNumber.All(char.IsDigit))
            return 6;

        if (!int.TryParse(price, out int parsedPrice) || parsedPrice <= 0)
            return 7;

        return 0;
    }

    public void AddClient()
    {
        int result = CheckData(
            Name,
            RoomNumber,
            StartDate,
            EndDate,
            PassportSeriesNumber,
            PassportNumber,
            Price);

        if (result != 0)
            Console.WriteLine("Check data");
    }

    public void OpenWindow()
    {
        StaticFields.window = StaticFields.oldWindow;
        (new SecondWindow()).Show();
        StaticFields.window.Close();
    }
}