namespace SpaMinimalAPI.WeatherApi.api
{
    public class Weather
    {
        public int ID { get; set; }
        public string? Summary { get; set; }
        public int TemperatureC { get; set; }
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
}
