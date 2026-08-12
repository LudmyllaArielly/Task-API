using Task.Communication.Responses;

namespace Task.Application.UseCases.Task.Get;

public class GetAllTaskUseCase
{
    public ResponseAllTaskJson Execute()
    {
        return new ResponseAllTaskJson
        {
            Tasks = new List<ResponseShortTaskJson>
            {
                new ResponseShortTaskJson
                {
                    Id = 1,
                    Name = "Lavar o carro",
                    Description = "Lavar o carro as 08h",
                    Priority = Communication.Requests.TaskPriority.LOW,
                    IsCompleted = false
                },
                new ResponseShortTaskJson
                {
                    Id = 2,
                    Name = "Comprar mantimentos",
                    Description = "Comprar mantimentos para a semana",
                    Priority = Communication.Requests.TaskPriority.MEDIUM,
                    IsCompleted = false
                },
                new ResponseShortTaskJson
                {
                    Id = 3,
                    Name = "Fazer exercícios",
                    Description = "Fazer exercícios por 30 minutos",
                    Priority = Communication.Requests.TaskPriority.HIGH,
                    IsCompleted = true
                }
            }
        };
    }
}
