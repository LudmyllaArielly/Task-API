using Task.Communication.Requests;
using Task.Communication.Responses;

namespace Task.Application.UseCases.Task.GetById;

public class GetTaskByIdUseCase
{
    public ResponseTaskJson Execute(int id)
    {
        return new ResponseTaskJson
        {
           Name = "Sample Task",
           Description = "This is a sample task description.",
           Priority = TaskPriority.MEDIUM,
           IsCompleted = false
        };
    }
}
