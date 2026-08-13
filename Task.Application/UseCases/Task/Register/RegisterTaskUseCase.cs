using Task.Communication.Requests;
using Task.Communication.Responses;

namespace Task.Application.UseCases.Task.Register;

public class RegisterTaskUseCase
{
    public ResponseTaskJson Execute(RequestTaskJson request)
    {
        return new ResponseTaskJson()
        {
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority,
            IsCompleted = false,
        };
    }
}
