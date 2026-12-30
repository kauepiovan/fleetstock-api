# Backlog — FleetStock API



> **Estrutura do Quadro (GitHub Projects):** `Backlog` | `In Progress` | `In Review` | `Done`  

> **Labels:** `setup`, `database`, `feat`, `security`, `tests`, `docs`



---



## Sprint 1 — Core da API e Testes (Semana 1)



### #1 — `[Setup] Initial .NET 10 solution, Docker PostgreSQL and Scalar`

**Label:** `setup` | **Dia previsto:** Dia 1



- [X] - Criar a solution `FleetStock.sln` com `src/FleetStock.Api` (`--use-controllers`) e `tests/FleetStock.UnitTests` (com referência para a API).

- [X] - Adicionar `.gitignore` padrão `.NET` e instalar os pacotes (`Scalar.AspNetCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`, `FluentValidation.DependencyInjectionExtensions`).

- [X] - Criar `docker-compose.yml` com PostgreSQL 17, `healthcheck` e volume persistente; validar conexão via DBeaver.

- [X] - Configurar a connection string local no `appsettings.Development.json`.

- [X] - Configurar `Program.cs` com OpenAPI + Scalar (`/scalar/v1`) e criar endpoint `GET /health` retornando `200 OK`.

- [X] - Criar o `SPEC.md` da Semana 1 e o rascunho inicial do `README.md`.



### #2 — `[Database] Model Product and StockMovement entities with EF Core`

**Label:** `database` | **Dia previsto:** Dia 2



- [X] - Criar as entidades `Product` (`Id`, `Sku`, `Name`, `Category`, `MinimumStock`, `CurrentStock`, `IsActive`, `CreatedAt`, `UpdatedAt`) e `StockMovement` (`Id`, `ProductId`, `Type`, `Quantity`, `Reason`, `CreatedAt`).

- [X] - Criar `AppDbContext` e classes `IEntityTypeConfiguration<T>` separadas para cada entidade.

- [X] - Garantir índice único (`IsUnique()`) em `Product.Sku` e chave estrangeira com `DeleteBehavior.Restrict`.

- [X] - Registrar o `AppDbContext` com `UseNpgsql`, gerar a migration `InitialCreate` e aplicar no banco (`dotnet ef database update`).

- [X] - Confirmar tabelas, colunas e constraints pelo DBeaver.



### #3 — `[Feat] Implement Products CRUD with DTOs and FluentValidation`

**Label:** `feat` | **Dia previsto:** Dia 3



- [X] - Criar DTOs com `record` (`CreateProductRequest`, `UpdateProductRequest`, `ProductResponse`, `PagedResponse<T>`) sem expor entidades do EF Core.

- [X] - Criar validadores `FluentValidation` (SKU obrigatório sem espaços, nome com mínimo 3 caracteres, estoques `>= 0`).

- [X] - Implementar `IProductRepository` e `ProductRepository` (registrado via DI) encapsulando todo o acesso ao `AppDbContext`:

  - [X] - Verificação de duplicidade de SKU (incluindo produtos inativos), criação, atualização cadastral e *soft delete*.

  - [X] - Listagem paginada com filtros `search`/`category`, apenas ativos e `.AsNoTracking()`, além de busca por `Id`.

- [X] - Implementar `IProductService` / `ProductService` (consumindo `IProductRepository`, sem acesso direto ao `AppDbContext`) e `ProductsController`:

  - [X] - `POST /api/products` (`201 Created` ou `409 Conflict` para SKU duplicado).

  - [X] - `GET /api/products` com paginação, filtros `search`/`category`, apenas ativos e `.AsNoTracking()`.

  - [X] - `GET /api/products/{id}` (`200 OK` ou `404 Not Found`).

  - [X] - `PUT /api/products/{id}` atualizando apenas dados cadastrais (sem permitir editar `CurrentStock`).

  - [X] - `DELETE /api/products/{id}` realizando *soft delete* (`IsActive = false`) com retorno `204 No Content`.



### #4 — `[Feat] Add global exception handling with ProblemDetails`

**Label:** `feat` | **Dia previsto:** Dia 3



- [ ] - Criar exceções de domínio claras (`NotFoundException`, `DuplicateSkuException`, `InsufficientStockException`) e refatorar os `Services` (ex.: `ProductService`) para lançá-las no lugar de retornos nulos/ambíguos.

- [ ] - Implementar um `IExceptionHandler` global retornando respostas no padrão RFC 9457 (`ProblemDetails`) com os status HTTP adequados (`404`, `409`, `400`, `500`) sem vazar stack traces em produção.



### #5 — `[Feat] Implement stock movement with ACID transaction and negative stock protection`

**Label:** `feat` | **Dia previsto:** Dia 4



- [ ] - Criar `IStockMovementRepository` e `StockMovementRepository` (e adaptar `IProductRepository` se necessário), encapsulando a persistência de movimentações e a coordenação da transação explícita (`BeginTransactionAsync`) sem expor o `AppDbContext` nos services (via método transacional no repositório ou abstração dedicada como `IUnitOfWork`).

- [ ] - Criar `IStockMovementService` / `StockMovementService` (consumindo `IProductRepository` e `IStockMovementRepository`) e `StockMovementsController` com `POST /api/movements` (`ProductId`, `Type`, `Quantity`, `Reason`).

- [ ] - Validar produto ativo e `Quantity > 0`.

- [ ] - Executar atualização de `Product.CurrentStock` e inserção de `StockMovement` dentro de uma transação explícita (`BeginTransactionAsync`) coordenada pela camada de repositório/persistência.

- [ ] - Bloquear saídas maiores que o saldo atual retornando `409 Conflict` e garantindo no banco que nenhuma movimentação órfã foi persistida.



### #6 — `[Feat] Add stock movement history and low-stock alert endpoints`

**Label:** `feat` | **Dia previsto:** Dia 4



- [ ] - Implementar consulta paginada no `IStockMovementRepository` / `StockMovementRepository` (com `.AsNoTracking()`, filtros opcionais `productId`, `type`, `from`, `to` e ordenação do mais recente para o mais antigo) e expor via `StockMovementService` no endpoint `GET /api/movements`.

- [ ] - Implementar consulta de estoque baixo no `IProductRepository` / `ProductRepository` (produtos ativos com `CurrentStock <= MinimumStock`, ordenados pelo maior déficit primeiro e `.AsNoTracking()`) e expor via `ProductService` no endpoint `GET /api/products/low-stock`.



### #7 — `[Tests] Add xUnit unit tests for domain rules and validators`

**Label:** `tests` | **Dia previsto:** Dia 5



- [ ] - Encapsular a regra de movimentação de saldo na própria entidade `Product` (ex.: `ApplyMovement`).

- [ ] - Escrever de 8 a 10 testes unitários no `FleetStock.UnitTests` (padrão AAA) cobrindo entrada válida, saída válida, saldo insuficiente, quantidade `<= 0`, produto inativo e validações do `CreateProductRequest`.

- [ ] - Garantir `dotnet test` passando 100% sem erros.



### #8 — `[Chore] Create idempotent DatabaseSeeder for development`

**Label:** `database` | **Dia previsto:** Dia 5



- [ ] - Criar `DatabaseSeeder` em `Infrastructure/Persistence/` executado apenas em ambiente `Development` quando a tabela `Products` estiver vazia (utilizando os repositórios `IProductRepository` / `IStockMovementRepository` ou o `AppDbContext` diretamente na camada de persistência, sem acoplar o seed aos `Services`).

- [ ] - Inserir 10 produtos realistas de frota/estoque (filtros, pneus, pastilhas, correias) e movimentações iniciais de exemplo.



---



## Sprint 2 — Segurança, Relatórios e Entrega Final (Semana 2)



### #9 — `[Security] Implement User registration, login and JWT authentication`

**Label:** `security`



- [ ] - Criar entidade `User` com papéis (`Admin` e `Operador`) e hash seguro de senha (BCrypt ou ASP.NET Identity).

- [ ] - Criar `IUserRepository` / `UserRepository` (para persistência e busca de usuários por e-mail/ID) e `IAuthService` / `AuthService` (consumindo `IUserRepository`).

- [ ] - Implementar endpoints `POST /api/auth/register` e `POST /api/auth/login` via `AuthController`, gerando token JWT com claims de `Id` e `Role`.

- [ ] - Armazenar a chave de assinatura do JWT localmente usando `dotnet user-secrets` (nunca hardcoded no código ou no `appsettings.json`).



### #10 — `[Security] Apply RBAC authorization and link movements to authenticated user`

**Label:** `security`



- [ ] - Adicionar `UserId` na entidade `StockMovement` via nova migration e atualizar `IStockMovementRepository` / `StockMovementRepository` e `StockMovementService` para persistir e retornar quem realizou cada movimentação.

- [ ] - Aplicar `[Authorize]` nas rotas: apenas `Admin` pode cadastrar, editar ou inativar produtos; `Admin` e `Operador` podem consultar e registrar movimentações.

- [ ] - Configurar autenticação Bearer no Scalar para testar rotas protegidas pelo navegador.



### #11 — `[Feat] Create operational stock report endpoint and auth tests`

**Label:** `feat` `tests`



- [ ] - Implementar consultas consolidadas na camada de repositórios (`IReportRepository` / `ReportRepository` ou consultas dedicadas em `IStockMovementRepository` e `IProductRepository`), orquestradas via `IReportService` / `ReportService`, para expor o endpoint de relatório por período, tipo de movimentação e itens críticos com paginação.

- [ ] - Adicionar testes unitários/integração cobrindo regras de acesso por perfil e geração do relatório (incluindo testes dos services com interfaces de repositório mockadas/fakes).



### #12 — `[Docs] Finalize README, architecture notes and API test collection`

**Label:** `docs`



- [ ] - Atualizar o `README.md` final em inglês com descrição do problema de negócio, decisões técnicas (arquitetura em camadas com Repository Pattern, transação ACID, soft delete, RBAC, `ProblemDetails`) e passo a passo de execução em 3 comandos.

- [ ] - Exportar coleção do Postman/Insomnia (ou documentar os payloads de teste direto no README/Scalar).
