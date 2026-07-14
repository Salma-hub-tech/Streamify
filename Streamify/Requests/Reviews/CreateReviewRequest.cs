namespace Streamfy.Requests.Reviews
{
    public class CreateReviewRequest
    {
        public int ContentId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}
