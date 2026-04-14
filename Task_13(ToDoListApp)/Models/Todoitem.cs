namespace Task_13_ToDoListApp_.Models
{
    public class Todoitem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime DeadLine { get; set; }

        public string FilePath { get; set; } = "Not found";

    }
}
