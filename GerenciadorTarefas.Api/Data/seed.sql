-- Popula a tabela de Usuários
INSERT INTO Usuarios (Id, Nome, Sobrenome, Email) VALUES
(1, 'Marcos', 'Guibson', 'marcos.guibson@email.com'),
(2, 'Ana', 'Silva', 'ana.silva@email.com'),
(3, 'Lucas', 'Oliveira', 'lucas.oliveira@email.com'),
(4, 'Carla', 'Souza', 'carla.souza@email.com');

-- Popula a tabela de Tarefas
-- Status: 1 = Pendente, 2 = EmAndamento, 3 = Concluida
INSERT INTO Tarefas (Titulo, Descricao, DataCriacao, DataConclusao, Status, UsuarioId) VALUES
('Configurar ambiente .NET', 'Instalar SDK, EF Core e configurar conexão com SQLite.', '2026-12-04 10:00:00', '2026-12-04 11:30:00', 3, 1),
('Criar Models e Migrations', 'Definir entidades Tarefa e Usuario e gerar migration inicial.', '2026-12-04 14:00:00', '2026-12-04 15:20:00', 3, 1),
('Implementar TarefaService', 'Criar interface e serviço com operações CRUD e alteração de status.', '2026-12-05 09:00:00', NULL, 2, 1),
('Criar endpoints no Controller', 'Expor rotas GET, POST, PUT, PATCH e DELETE no Swagger.', '2026-12-05 10:30:00', NULL, 1, 2),
('Revisar validações e DTOs', 'Garantir retorno adequado de status HTTP 200, 201, 204 e 404.', '2026-12-05 11:00:00', NULL, 2, 3),
('Escrever README do projeto', 'Documentar estrutura, decisões técnicas e passos para execução.', '2026-12-05 11:15:00', NULL, 1, 4),
('Tarefa sem usuário atribuído', 'Exemplo de tarefa criada sem vínculo inicial com um usuário.', '2026-12-05 11:30:00', NULL, 1, NULL);
