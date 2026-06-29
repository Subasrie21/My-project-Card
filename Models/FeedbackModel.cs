namespace CardProject.Models
{
    public class FeedbackModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }       // 1 to 5
        public DateTime CreatedAt { get; set; }
    }
}
