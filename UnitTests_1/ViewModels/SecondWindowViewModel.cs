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
    
    private string? _selectedPartnerType;
    public string? SelectedPartnerType
    {
        get => _selectedPartnerType;
        set => SetProperty(ref _selectedPartnerType, value);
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

    public int CheckData2(
        string? partnerType,
        string? name,
        string? director,
        string? email,
        string? phone,
        string? adress,
        string? inn,
        string? rating)
    {
        if (string.IsNullOrWhiteSpace(partnerType))
            return 1;
        
        if (string.IsNullOrWhiteSpace(name))
            return 2;
        
        if (string.IsNullOrWhiteSpace(director))
            return 3;
        
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            return 4;
        
        if (string.IsNullOrWhiteSpace(phone) ||
            phone.Length < 10 ||
            !phone.All(char.IsDigit))
            return 5;
        
        if (string.IsNullOrWhiteSpace(adress))
            return 6;
        
        if (string.IsNullOrWhiteSpace(inn) ||
            !(inn.Length == 10 || inn.Length == 12) ||
            !inn.All(char.IsDigit))
            return 7;
        
        if (!int.TryParse(rating, out int r) || r < 1 || r > 5)
            return 8;

        return 0;
    }

    public void addPartner()
    {
        int result = CheckData2(
            SelectedPartnerType,
            Name,
            Director,
            Email,
            Phone,
            Adress,
            INN,
            Rating);

        if (result != 0)
        {
            Console.WriteLine($"Ошибка: {result}");
        }
    }

}