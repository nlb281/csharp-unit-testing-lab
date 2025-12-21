using JetBrains.Annotations;
using UnitTests_1.ViewModels;
using Xunit;

namespace UnitTests_1.Tests.ViewModels;

[TestSubject(typeof(SecondWindowViewModel))]
public class SecondWindowViewModelTest
{

    private readonly SecondWindowViewModel _vm = new();

    private const string ValidPartnerType = "Type1";
    private const string ValidName = "ООО Ромашка";
    private const string ValidDirector = "Иванов И.И.";
    private const string ValidEmail = "test@mail.ru";
    private const string ValidPhone = "89991234567";
    private const string ValidAdress = "Москва";
    private const string ValidINN = "1234567890";
    private const string ValidRating = "5";

    // 1. Все данные корректны
    [Fact]
    public void CheckData_AllValid_Returns0()
    {
        int result = _vm.CheckData2(
            ValidPartnerType,
            ValidName,
            ValidDirector,
            ValidEmail,
            ValidPhone,
            ValidAdress,
            ValidINN,
            ValidRating);

        Assert.Equal(0, result);
    }

    // 2. PartnerType не выбран
    [Fact]
    public void CheckData_EmptyPartnerType_Returns1()
    {
        int result = _vm.CheckData2(
            "", ValidName, ValidDirector, ValidEmail,
            ValidPhone, ValidAdress, ValidINN, ValidRating);

        Assert.Equal(1, result);
    }

    // 3. Пустое Name
    [Fact]
    public void CheckData_EmptyName_Returns2()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, "", ValidDirector, ValidEmail,
            ValidPhone, ValidAdress, ValidINN, ValidRating);

        Assert.Equal(2, result);
    }

    // 4. Пустой Director
    [Fact]
    public void CheckData_EmptyDirector_Returns3()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, "",
            ValidEmail, ValidPhone, ValidAdress,
            ValidINN, ValidRating);

        Assert.Equal(3, result);
    }

    // 5. Некорректный Email
    [Fact]
    public void CheckData_InvalidEmail_Returns4()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, ValidDirector,
            "mail.ru", ValidPhone, ValidAdress,
            ValidINN, ValidRating);

        Assert.Equal(4, result);
    }

    // 6. Некорректный Phone
    [Fact]
    public void CheckData_InvalidPhone_Returns5()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, ValidDirector,
            ValidEmail, "12AB",
            ValidAdress, ValidINN, ValidRating);

        Assert.Equal(5, result);
    }

    // 7. Пустой Adress
    [Fact]
    public void CheckData_EmptyAdress_Returns6()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, ValidDirector,
            ValidEmail, ValidPhone,
            "", ValidINN, ValidRating);

        Assert.Equal(6, result);
    }

    // 8. Некорректный INN
    [Fact]
    public void CheckData_InvalidINN_Returns7()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, ValidDirector,
            ValidEmail, ValidPhone,
            ValidAdress, "123", ValidRating);

        Assert.Equal(7, result);
    }

    // 9. Некорректный Rating
    [Fact]
    public void CheckData_InvalidRating_Returns8()
    {
        int result = _vm.CheckData2(
            ValidPartnerType, ValidName, ValidDirector,
            ValidEmail, ValidPhone,
            ValidAdress, ValidINN, "10");

        Assert.Equal(8, result);
    }
}