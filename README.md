# Gerenciador de Tarefas API

API REST desenvolvida em **C# (.NET)** como solução para o desafio técnico de Desenvolvedor C# .NET Júnior da **TCL SEMP**.

---

## 1. Descrição da solução

A aplicação permite o cadastro, consulta, edição, alteração de status e exclusão de **Tarefas**, com persistência em banco de dados local **SQLite** via **Entity Framework Core**.

Como extensão da modelagem, também foi implementado o módulo de **Usuários** com relacionamento `1:N` (um usuário pode possuir várias tarefas), mantendo o vínculo opcional para que tarefas possam ser criadas e gerenciadas de forma independente.

---

## 2. Tecnologias utilizadas

- **.NET 11** (ASP.NET Core Web API)
- **Entity Framework Core 11** + **Migrations**
- **SQLite** (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **Git & GitHub**

---

## 3. Como executar o projeto

### Pré-requisitos
- [.NET SDK 11](https://dotnet.microsoft.com/download) (ou compatível)
- (Opcional) `dotnet-ef` para rodar migrations manualmente:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Passo a passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/mguibtech/gerenciador-tarefas-api-.git
   cd gerenciador-tarefas-api
   ```

2. **Acesse a pasta da API e restaure as dependências:**
   ```bash
   cd GerenciadorTarefas.Api
   dotnet restore
   ```

3. **Aplique as migrations para criar/atualizar o banco local (`tarefas.db`):**
   ```bash
   dotnet ef database update
   ```
   *(Opcional: caso queira popular o banco com dados iniciais, execute o script `Data/seed.sql` via DBeaver ou `sqlite3 tarefas.db < Data/seed.sql`.)*

4. **Execute a aplicação:**
   ```bash
   dotnet run
   ```

5. **Acesse a documentação interativa (Swagger):**
   Abra no navegador:
   ```
   http://localhost:5222/swagger
   ```

---

## 4. Estrutura do projeto

```text
gerenciador-tarefas-api/
├── GerenciadorTarefas.slnx
└── GerenciadorTarefas.Api/
    ├── Controllers/        # Endpoints REST (TarefasController, UsuarioController)
    ├── Data/               # AppDbContext e script seed.sql
    ├── Dto/                # Objetos de entrada para criação e edição (Tarefas, Usuario)
    ├── Enums/              # StatusTarefa (Pendente, EmAndamento, Concluida)
    ├── Migrations/         # Histórico de migrations do Entity Framework Core
    ├── Models/             # Entidades de domínio e ResponseModel<T>
    ├── Services/           # Interfaces e regras de negócio (TarefasService, UsuarioService)
    ├── appsettings.json    # String de conexão com o SQLite
    └── Program.cs          # Configuração de serviços, DI, Swagger e JSON
```

### Principais Endpoints

#### Tarefas (`/api/Tarefas`)
- `GET /api/Tarefas/ListarTarefas` — Lista todas as tarefas (com usuário vinculado, se houver)
- `GET /api/Tarefas/BuscarTarefaPorId/{idTarefa}` — Consulta uma tarefa específica por ID
- `GET /api/Tarefas/ListarTarefasPorUsuario/{usuarioId}` — Lista tarefas vinculadas a um usuário
- `POST /api/Tarefas/CriarTarefa` — Cria uma nova tarefa (status inicial `Pendente` e `DataCriacao` automática)
- `PUT /api/Tarefas/AtualizarTarefa/{idTarefa}` — Edita título, descrição e status da tarefa
- `PATCH /api/Tarefas/AlterarStatusTarefa/{idTarefa}` — Altera apenas o status (`Pendente`, `EmAndamento`, `Concluida`)
- `DELETE /api/Tarefas/DeletarTarefa/{tarefaId}` — Exclui uma tarefa

#### Usuários (`/api/Usuario`)
- `GET /api/Usuario/ListarUsuarios` — Lista todos os usuários
- `GET /api/Usuario/BuscarUsuarioPorId/{idUsuario}` — Busca usuário por ID
- `GET /api/Usuario/BuscarUsuarioPorIdTarefa/{idTarefa}` — Busca o usuário responsável por uma tarefa
- `POST /api/Usuario/CriarUsuario` — Cria um novo usuário
- `PUT /api/Usuario/AtualizarUsuario/{idUsuario}` — Atualiza dados do usuário
- `DELETE /api/Usuario/DeletarUsuario/{idUsuario}` — Remove o usuário (desvinculando suas tarefas antes)

---

## 5. Decisões técnicas

- **API REST com Swagger:** escolhida para manter o foco na modelagem, regras de negócio e facilidade de teste direto pelo navegador.
- **SQLite como banco local:** adotado por ser o banco preferencial do desafio e dispensar configuração de servidor externo, facilitando a execução em qualquer ambiente (macOS, Linux ou Windows).
- **Separação em camadas (Controller → Service → DbContext):** os controllers apenas recebem as requisições HTTP e delegam a lógica para os services injetados via interface (`ITarefasInterface`, `IUsuarioInterface`), facilitando manutenção e testabilidade.
- **Uso de DTOs e `ResponseModel<T>`:** evita expor entidades diretamente na entrada dos endpoints (impedindo alteração indevida de campos como `Id` e `DataCriacao`) e padroniza o retorno da API (`dados`, `mensagem`, `status`).
- **Relacionamento opcional (`UsuarioId` anulável) e exclusão segura:** permite cadastrar tarefas sem usuário obrigatório e, ao excluir um usuário, suas tarefas têm `UsuarioId` definido como `null` antes da remoção para preservar a integridade referencial.
- **Serialização de Enum como texto (`JsonStringEnumConverter`) e `DataConclusao` automática:** exibe os status de forma legível (`Pendente`, `EmAndamento`, `Concluida`) no JSON/Swagger e preenche/limpa `DataConclusao` automaticamente conforme a transição de status.

---

## 6. Melhorias futuras

- Implementar **paginação e filtros** (por status e usuário) na listagem de tarefas.
- Adicionar **validação de dados** com *Data Annotations* ou *FluentValidation* nos DTOs.
- Retornar **códigos HTTP semânticos** mais granulares nos controllers (`201 Created`, `400 Bad Request`, `404 Not Found`).
- Criar projeto de **testes unitários e de integração** com **xUnit** e **EF Core InMemory / WebApplicationFactory**.
- Adicionar **autenticação/autorização (JWT)** e **Docker** para padronizar o deploy.
