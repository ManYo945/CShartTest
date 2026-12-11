namespace RestClientPractice;

public class CreatePostRequest
{
    public int UserId { get; set; }

    public required string Title { get; set; }

    public required string Body { get; set; }
}