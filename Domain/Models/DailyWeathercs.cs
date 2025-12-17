namespace Domain.Models
{
    using System.Text.Json.Serialization;

    public class DailyWeather
    {
        [JsonPropertyName("time")]
        public List<DateTime> Time { get; set; } = new List<DateTime>();

        [JsonPropertyName("temperature_2m_max")]
        public List<double> TemperatureMax { get; set; } = new List<double>();

        [JsonPropertyName("precipitation_sum")]
        public List<double> Precipitation { get; set; } = new List<double>();

        [JsonPropertyName("windspeed_10m_max")]
        public List<double> WindSpeed { get; set; } = new List<double>();
    }

}
