namespace SmartBuildingControlCenter.Api.Models;

public class Room
{
    public int Number { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsOccupied { get; set; }
    public double? TemperatureCelsius { get; set; }
}
