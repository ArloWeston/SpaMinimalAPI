using SpaMinimalAPI.ToDoApi.api;

namespace SpaMinimalAPI.ToDoApi
{
    public class RouteToDo
    {
        public static WebApplication MapToDoApiRoutes(WebApplication app)
        {
            app.MapGet("/todo/{id}", (int id) =>
            {
                ToDoEnd te = new ToDoEnd();
                return te.GetToDo(id);
            });
            //add other routes as needed...
            return app;
        }
    }
}
