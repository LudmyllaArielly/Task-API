using Task.Communication.Requests;

namespace Task.Communication.Responses;

public class ResponseTaskJson
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public bool IsCompleted { get; set; }
}
