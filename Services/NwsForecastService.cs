using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Snowline.Models;

namespace Snowline.Services;

public sealed class NwsForecastService(HttpClient client, IMemoryCache cache, ILogger<NwsForecastService> logger)
{
    public async Task<IReadOnlyList<ForecastHour>?> GetHoursAsync(Resort resort, CancellationToken cancellation)
    {
        var point = FormattableString.Invariant($"points/{resort.Latitude:0.0000},{resort.Longitude:0.0000}");
        var now = DateTimeOffset.UtcNow;

        if (cache.TryGetValue(point, out ForecastHour[]? cached) && cached is not null)
            return Upcoming(cached, now);

        try
        {
            var lookup = await client.GetFromJsonAsync<PointResponse>(point, cancellation);
            if (!Uri.TryCreate(lookup?.Properties?.ForecastHourly, UriKind.Absolute, out var hourly)
                || hourly.Scheme != Uri.UriSchemeHttps || hourly.Host != client.BaseAddress!.Host)
                return null;

            var forecast = await client.GetFromJsonAsync<ForecastResponse>(hourly, cancellation);
            var hours = forecast?.Properties?.Periods?
                .Where(period => period.Temperature.HasValue && period.TemperatureUnit is "F" or "C")
                .Select(period => new ForecastHour(period.StartTime, period.EndTime,
                    period.TemperatureUnit == "C" ? period.Temperature!.Value * 1.8 + 32 : period.Temperature!.Value,
                    period.RelativeHumidity?.Value, period.WindSpeed ?? "—", period.ShortForecast ?? "—"))
                .OrderBy(hour => hour.StartTime)
                .ToArray();

            if (hours is null || hours.Length == 0)
                return null;

            cache.Set(point, hours, TimeSpan.FromMinutes(10));
            return Upcoming(hours, now);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
            || exception is OperationCanceledException && !cancellation.IsCancellationRequested)
        {
            logger.LogWarning(exception, "NWS forecast failed for {Point}", point);
            return null;
        }
    }

    private static ForecastHour[] Upcoming(ForecastHour[] hours, DateTimeOffset now) =>
        hours.Where(hour => hour.EndTime > now && hour.StartTime < now.AddHours(24)).ToArray();

    private sealed record PointResponse(PointProperties? Properties);
    private sealed record PointProperties(string? ForecastHourly);
    private sealed record ForecastResponse(ForecastProperties? Properties);
    private sealed record ForecastProperties(Period[]? Periods);
    private sealed record RelativeHumidity(int? Value);
    private sealed record Period(DateTimeOffset StartTime, DateTimeOffset EndTime, double? Temperature,
        string? TemperatureUnit, RelativeHumidity? RelativeHumidity, string? WindSpeed, string? ShortForecast);
}
