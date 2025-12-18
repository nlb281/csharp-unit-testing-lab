using System;
using JetBrains.Annotations;
using UnitTests_1.ViewModels;
using Xunit;

namespace UnitTests_1.Tests.ViewModels;

[TestSubject(typeof(MainWindowViewModel))]
public class MainWindowViewModelTest
{
    private readonly MainWindowViewModel _vm = new();

    private const string ValidName = "Иванов";
    private const string ValidRoom = "101";
    private static readonly DateTime ValidStart = new(2025, 1, 10);
    private static readonly DateTime ValidEnd = new(2025, 1, 15);
    private const string ValidSeries = "1234";
    private const string ValidPassport = "567890";
    private const string ValidPrice = "5000";

    // 1. Все данные корректны
    [Fact]
    public void CheckData_AllValid_Returns0()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, ValidStart, ValidEnd,
            ValidSeries, ValidPassport, ValidPrice);

        Assert.Equal(0, result);
    }

    // 2. Пустое имя
    [Fact]
    public void CheckData_EmptyName_Returns1()
    {
        int result = _vm.CheckData(
            "", ValidRoom, ValidStart, ValidEnd,
            ValidSeries, ValidPassport, ValidPrice);

        Assert.Equal(1, result);
    }

    // 3. Комната не выбрана
    [Fact]
    public void CheckData_EmptyRoom_Returns2()
    {
        int result = _vm.CheckData(
            ValidName, "", ValidStart, ValidEnd,
            ValidSeries, ValidPassport, ValidPrice);

        Assert.Equal(2, result);
    }

    // 4. Даты не заданы
    [Fact]
    public void CheckData_NullDates_Returns3()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, null, null,
            ValidSeries, ValidPassport, ValidPrice);

        Assert.Equal(3, result);
    }

    // 5. Дата окончания раньше даты начала
    [Fact]
    public void CheckData_EndBeforeStart_Returns4()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, ValidEnd, ValidStart,
            ValidSeries, ValidPassport, ValidPrice);

        Assert.Equal(4, result);
    }

    // 6. Неверная серия паспорта
    [Fact]
    public void CheckData_InvalidPassportSeries_Returns5()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, ValidStart, ValidEnd,
            "12A4", ValidPassport, ValidPrice);

        Assert.Equal(5, result);
    }

    // 7. Неверный номер паспорта
    [Fact]
    public void CheckData_InvalidPassportNumber_Returns6()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, ValidStart, ValidEnd,
            ValidSeries, "123", ValidPrice);

        Assert.Equal(6, result);
    }

    // 8. Цена некорректна
    [Fact]
    public void CheckData_InvalidPrice_Returns7()
    {
        int result = _vm.CheckData(
            ValidName, ValidRoom, ValidStart, ValidEnd,
            ValidSeries, ValidPassport, "abc");

        Assert.Equal(7, result);
    }
}
