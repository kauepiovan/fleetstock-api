# Backlog — FleetStock API



> **Estrutura do Quadro (GitHub Projects):** `Backlog` | `In Progress` | `In Review` | `Done`  

> **Labels:** `setup`, `database`, `feat`, `security`, `tests`, `docs`



---



## Sprint 1 — Core da API e Testes (Semana 1)



### #1 — `[Setup] Initial .NET 10 solution, Docker PostgreSQL and Scalar`

**Label:** `setup` | **Dia previsto:** Dia 1



- [X] - Criar a solution `FleetStock.sln` com `src/FleetStock.Api` (`--use-controllers`) e `tests/FleetStock.UnitTests` (com referência para a API).

- [X] - Adicionar `.gitignore` padrão `.NET` e instalar os pacotes (`Scalar.AspNetCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`, `FluentValidation.DependencyInjectionExtensions`).

- [ ] - Criar `docker-compose.yml` com PostgreSQL 17, `healthcheck` e volume persistente; validar conexão via DBeaver.

- [X] - Configurar a connection string local no `appsettings.Development.json`.

- [X] - Configurar `Program.cs` com OpenAPI + Scalar (`/scalar/v1`) e criar endpoint `GET /health` retornando `200 OK`.

- [X] - Criar o `SPEC.md` da Semana 1 e o rascunho inicial do `README.md`.



### #2 — `[Database] Model Product and StockMovement entities with EF Core`

**Label:** `database` | **Dia previsto:** Dia 2



- [ ] - Criar as entidades `Product` (`Id`, `Sku`, `Name`, `Category`, `MinimumStock`, `CurrentStock`, `IsActive`, `CreatedAt`, `UpdatedAt`) e `StockMovement` (`Id`, `ProductId`, `Type`, `Quantity`, `Reason`, `CreatedAt`).

- [ ] - Criar `AppDbContext` e classes `IEntityTypeConfiguration<T>` separadas para cada entidade.

- [ ] - Garantir índice único (`IsUnique()`) em `Product.Sku` e chave estrangeira com `DeleteBehavior.Restrict`.

- [ ] - Registrar o `AppDbContext` com `UseNpgsql`, gerar a migration `InitialCreate` e aplicar no banco (`dotnet ef database update`).

- [ ] - Confirmar tabelas, colunas e constraints pelo DBeaver.



### #3 — `[Feat] Implement Products CRUD with DTOs and FluentValidation`

**Label:** `feat` | **Dia previsto:** Dia 3



- [ ] - Criar DTOs com `record` (`CreateProductRequest`, `UpdateProductRequest`, `ProductResponse`, `PagedResponse<T>`) sem expor entidades do EF Core.

- [ ] - Criar validadores `FluentValidation` (SKU obrigatório sem espaços, nome com mínimo 3 caracteres, estoques `>= 0`).

- [ ] - Implementar `ProductService` e `ProductsController`:

  - [ ] - `POST /api/products` (`201 Created` ou `409 Conflict` para SKU duplicado).

  - [ ] - `GET /api/products` com paginação, filtros `search`/`category`, apenas ativos e `.AsNoTracking()`.

  - [ ] - `GET /api/products/{id}` (`200 OK` ou `404 Not Found`).

  - [ ] - `PUT /api/products/{id}` atualizando apenas dados cadastrais (sem permitir editar `CurrentStock`).

  - [ ] - `DELETE /api/products/{id}` realizando *soft delete* (`IsActive = false`) com retorno `204 No Content`.



### #4 — `[Feat] Add global exception handling with ProblemDetails`

**Label:** `feat` | **Dia previsto:** Dia 3



- [ ] - Criar exceções de domínio claras (`NotFoundException`, `DuplicateSkuException`, `InsufficientStockException`).

- [ ] - Implementar um `IExceptionHandler` global retornando respostas no padrão RFC 9457 (`ProblemDetails`) com os status HTTP adequados (`404`, `409`, `400`, `500`) sem vazar stack traces em produção.



### #5 — `[Feat] Implement stock movement with ACID transaction and negative stock protection`

**Label:** `feat` | **Dia previsto:** Dia 4



- [ ] - Criar `StockMovementService` e `StockMovementsController` com `POST /api/movements` (`ProductId`, `Type`, `Quantity`, `Reason`).

- [ ] - Validar produto ativo e `Quantity > 0`.

- [ ] - Executar atualização de `Product.CurrentStock` e inserção de `StockMovement` dentro de uma transação explícita (`BeginTransactionAsync`).

- [ ] - Bloquear saídas maiores que o saldo atual retornando `409 Conflict` e garantindo no banco que nenhuma movimentação órfã foi persistida.



### #6 — `[Feat] Add stock movement history and low-stock alert endpoints`

**Label:** `feat` | **Dia previsto:** Dia 4



- [ ] - Implementar `GET /api/movements` paginado com filtros opcionais (`productId`, `type`, `from`, `to`) ordenado do mais recente para o mais antigo.

- [ ] - Implementar `GET /api/products/low-stock` listando produtos ativos com `CurrentStock <= MinimumStock`, ordenados pelo maior déficit primeiro.



### #7 — `[Tests] Add xUnit unit tests for domain rules and validators`

**Label:** `tests` | **Dia previsto:** Dia 5



- [ ] - Encapsular a regra de movimentação de saldo na própria entidade `Product` (ex.: `ApplyMovement`).

- [ ] - Escrever de 8 a 10 testes unitários no `FleetStock.UnitTests` (padrão AAA) cobrindo entrada válida, saída válida, saldo insuficiente, quantidade `<= 0`, produto inativo e validações do `CreateProductRequest`.

- [ ] - Garantir `dotnet test` passando 100% sem erros.



### #8 — `[Chore] Create idempotent DatabaseSeeder for development`

**Label:** `database` | **Dia previsto:** Dia 5



- [ ] - Criar `DatabaseSeeder` executado apenas em ambiente `Development` quando a tabela `Products` estiver vazia.

- [ ] - Inserir 10 produtos realistas de frota/estoque (filtros, pneus, pastilhas, correias) e movimentações iniciais de exemplo.



---



## Sprint 2 — Segurança, Relatórios e Entrega Final (Semana 2)



### #9 — `[Security] Implement User registration, login and JWT authentication`

**Label:** `security`



- [ ] - Criar entidade `User` com papéis (`Admin` e `Operador`) e hash seguro de senha (BCrypt ou ASP.NET Identity).

- [ ] - Implementar endpoints `POST /api/auth/register` e `POST /api/auth/login` gerando token JWT com claims de `Id` e `Role`.

- [ ] - Armazenar a chave de assinatura do JWT localmente usando `dotnet user-secrets` (nunca hardcoded no código ou no `appsettings.json`).



### #10 — `[Security] Apply RBAC authorization and link movements to authenticated user`

**Label:** `security`



- [ ] - Adicionar `UserId` na entidade `StockMovement` via nova migration para rastrear quem realizou cada movimentação.

- [ ] - Aplicar `[Authorize]` nas rotas: apenas `Admin` pode cadastrar, editar ou inativar produtos; `Admin` e `Operador` podem consultar e registrar movimentações.

- [ ] - Configurar autenticação Bearer no Scalar para testar rotas protegidas pelo navegador.



### #11 — `[Feat] Create operational stock report endpoint and auth tests`

**Label:** `feat` `tests`



- [ ] - Implementar endpoint consolidado de relatório por período, tipo de movimentação e itens críticos com paginação.

- [ ] - Adicionar testes unitários/integração cobrindo regras de acesso por perfil e geração do relatório.



### #12 — `[Docs] Finalize README, architecture notes and API test collection`

**Label:** `docs`



- [ ] - Atualizar o `README.md` final em inglês com descrição do problema de negócio, decisões técnicas (transação ACID, soft delete, RBAC, `ProblemDetails`) e passo a passo de execução em 3 comandos.

- [ ] - Exportar coleção do Postman/Insomnia (ou documentar os payloads de teste direto no README/Scalar).
