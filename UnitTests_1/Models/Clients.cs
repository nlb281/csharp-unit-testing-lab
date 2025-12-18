using System;

namespace UnitTests_1.Models;

public class Clients
{
    public string Name { get; set; }
    public string RoomNumber { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string PassportSeriesNumber { get; set; }
    public string PassportNumber { get; set; }
    public string Price { get; set; }
}