using SpaMinimalAPI.ToDoApi;
using SpaMinimalAPI.WeatherApi;
using SpaMinimalAPI.ContactsApi;

namespace SpaMinimalAPI
{
    public class RoutesAll
    {

        public static void MapAllRoutes(WebApplication app)
        {
            app = RouteContacts.MapContactsApiRoutes(app);
            app = RouteToDo.MapToDoApiRoutes(app);
            app = RouteWeather.MapWeatherApiRoutes(app);

        }
    }
}
