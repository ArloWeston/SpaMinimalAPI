namespace SpaMinimalAPI.WeatherApi.api
{
    public class WeatherEnd
    {
        // put db interactions here, maybe make class static?
        public Weather GetWeather(int id)
        {
            Weather wt = new Weather() { ID = id, Summary = "Sunny", TemperatureC = 25 };
            return wt;
        }
    }
}
