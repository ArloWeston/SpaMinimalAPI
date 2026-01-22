namespace SpaMinimalAPI.WeatherApi
{
    public class RouteWeather
    {
        public static WebApplication MapWeatherApiRoutes(WebApplication app)
        {
            app.MapGet("/weather/{id}", (int id) =>
            {
                var weatherEnd = new api.WeatherEnd();
                var weather = weatherEnd.GetWeather(id);
                return Results.Ok(weather);
            })
            .WithName("GetWeatherById")
            .WithTags("Weather API");
            return app;
        }
    }
}
