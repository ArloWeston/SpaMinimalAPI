namespace SpaMinimalAPI.ToDoApi.api
{
    public class ToDoEnd
    {
        // put db interactions here, maybe make class static?
        public ToDo GetToDo(int id)
        {
            ToDo td = new ToDo() { ID = id, Title = "Sample ToDo Item", IsCompleted = false };
            return td;
        }
    }
}
