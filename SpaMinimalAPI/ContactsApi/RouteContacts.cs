namespace SpaMinimalAPI.ContactsApi
{
    using SpaMinimalAPI.ContactsApi;
    using SpaMinimalAPI.ContactsApi.api;
    using System.Xml.Serialization;

    public class RouteContacts
    {

        public static WebApplication MapContactsApiRoutes(WebApplication app)
        {
            app.MapGet("/contacts/{id}", (int id) =>
            {
                ContactsEnd ce = new ContactsEnd();
                return ce.GetContact(id);
            });

            //add other routes as needed...
            return app;
        }
    }
}
