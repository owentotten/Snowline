using System.ComponentModel.DataAnnotations;

namespace Snowline.Models;

public sealed class Resort
{
    public Guid Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Required, StringLength(80)]
    public string Location { get; set; } = "";

    [Required, Range(-90, 90)]
    public double? Latitude { get; set; }

    [Required, Range(-180, 180)]
    public double? Longitude { get; set; }

    [Display(Name = "Maximum snowmaking temperature (°F)")]
    [Range(-40, 32)]
    public int ThresholdF { get; set; } = 28;
}

public sealed record ForecastHour(DateTimeOffset StartTime, DateTimeOffset EndTime,
    double TemperatureF, int? Humidity, string WindSpeed, string Conditions);

public sealed record ResortOutlook(Resort Resort, IReadOnlyList<ForecastHour>? Hours);
