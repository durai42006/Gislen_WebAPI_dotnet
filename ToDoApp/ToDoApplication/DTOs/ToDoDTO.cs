
namespace ToDoApplication.DTOs
{
    public class ToDoDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateOnly CreatedAt { get; set; }
    }
}
