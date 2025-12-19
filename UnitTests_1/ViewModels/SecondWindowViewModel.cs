using System;
using System.Collections.ObjectModel;
using System.Linq;
namespace UnitTests_1.ViewModels;

public class SecondWindowViewModel : ViewModelBase
{
    public ObservableCollection<string> PartnerType { get; } = new()
    {
        "Type1",
        "Type2",
        "Type3",
        "Type4"
    };

    private string? _name;

    public string? Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string? _director;

    public string? Director
    {
        get => _director;
        set => SetProperty(ref _director, value);
    }

    private string? _email;

    public string? Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string? _phone;

    public string? Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    private string? _adress;

    public string? Adress
    {
        get => _adress;
        set => SetProperty(ref _adress, value);
    }

    private string? _inn;

    public string? INN
    {
        get => _inn;
        set => SetProperty(ref _inn, value);
    }

    private string? _rating;

    public string? Rating
    {
        get => _rating;
        set => SetProperty(ref _rating, value);
    }

    public int CheckData(string? PartnerType,
        string? Name,
        string? Director,
        string? Email,
        string? Phone,
        string? Adress,
        string? Inn,
        string? Rating);


}