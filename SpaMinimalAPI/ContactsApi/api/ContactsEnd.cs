using System.Xml.Linq;

namespace SpaMinimalAPI.ContactsApi.api
{
    public class ContactsEnd
    {
        // put db interactions here, maybe make class static?
        public Contact GetContact(int id)
        {
            Contact ct = new Contact() { ID = id, Name = "John Doe", Email = "john.doe@examle.com" };
            return ct;
        }

    }
}
