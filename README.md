# Task (API) - Documentation

Descrição
- API simples de gerenciamento de tarefas escrita em .NET 8.

Requisitos
- .NET 8 SDK

Como compilar
1. No diretório raiz do repositório:

   dotnet build Task.slnx

Como executar
- Executar a API localmente:

  dotnet run --project Task.API/Task.API.csproj

- Ou abra a solução Task.slnx no Visual Studio e inicie a depuração.

Base URL
- Quando executada localmente, por padrão: http://localhost:5000 (ajuste conforme saída do dotnet run)

Endpoints

- POST /api/task
  - Descrição: Criar uma nova tarefa
  - Request (application/json): RequestTaskJson
	{
	  "name": "Nome da tarefa",
	  "description": "Descrição",
	  "priority": 1
	}
	Observação: priority é enum com valores: 0 = LOW, 1 = MEDIUM, 2 = HIGH
  - Response: 201 Created com ResponseTaskJson
  - Erros: 400 Bad Request com ResponseErrorsJson

- PUT /api/task/{id}
  - Descrição: Atualizar tarefa existente
  - Request: RequestTaskJson
  - Response: 204 No Content
  - Erros: 404 Not Found com ResponseErrorsJson

- GET /api/task
  - Descrição: Retorna todas as tarefas em formato resumido
  - Response: 200 OK com ResponseAllTaskJson ou 204 No Content se vazio

- GET /api/task/{id}
  - Descrição: Retorna os detalhes de uma tarefa
  - Response: 200 OK com ResponseTaskJson
  - Erros: 404 Not Found com ResponseErrorsJson

- DELETE /api/task/{id}
  - Descrição: Remove uma tarefa
  - Response: 204 No Content
  - Erros: 404 Not Found com ResponseErrorsJson

- PUT /api/task/complete/{id}
  - Descrição: Marca uma tarefa como concluída
  - Response: 204 No Content
  - Erros: 404 Not Found com ResponseErrorsJson

Modelos JSON (exemplos)
- RequestTaskJson
  {
	"name": "Comprar leite",
	"description": "Ir ao mercado",
	"priority": 0
  }

- ResponseTaskJson
  {
	"name": "Comprar leite",
	"description": "Ir ao mercado",
	"priority": 0,
	"isCompleted": false
  }

- ResponseShortTaskJson
  {
	"id": 1,
	"name": "Comprar leite",
	"description": "Ir ao mercado",
	"priority": 0,
	"isCompleted": false
  }

- ResponseAllTaskJson
  {
	"tasks": [ /* array de ResponseShortTaskJson */ ]
  }

- ResponseErrorsJson
  {
	"errors": [ "mensagem de erro" ]
  }

Exemplos com curl
- Criar tarefa:

  curl -X POST http://localhost:5000/api/task -H "Content-Type: application/json" -d '{"name":"Tarefa","description":"Desc","priority":1}'

- Marcar tarefa como concluída:

  curl -X PUT http://localhost:5000/api/task/complete/1

Swagger
- Se o projeto tiver Swagger configurado, abra /swagger quando a aplicação estiver em execução.

Testes
- Executar todos os testes:

  dotnet test

Contribuição
- Abra uma issue ou envie um pull request.

Licença
- Verifique ou adicione a licença adequada ao repositório.
