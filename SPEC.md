# FleetStock API — Especificação Técnica (Sprint 1 / Semana 1)

## 1. Visão Geral e Escopo
O **FleetStock API** é uma API REST para controle de estoque e movimentação operacional de peças e insumos de frota (filtros, pneus, pastilhas, correias, etc.).

### Dentro do Escopo (Semana 1 — Core da API e Testes)
- Setup da solution `.NET 10`, PostgreSQL 17 via Docker Compose, OpenAPI + Scalar e endpoint de healthcheck.
- Modelagem relacional com Entity Framework Core (`Product` e `StockMovement`) e migrations versionadas.
- CRUD completo de produtos com DTOs (`record`), validação com FluentValidation, paginação e *soft delete*.
- Tratamento global de exceções no padrão RFC 9457 (`ProblemDetails`).
- Registro de movimentações de estoque (`In` / `Out`) com transação ACID e proteção contra saldo negativo.
- Histórico paginado de movimentações e endpoint de alerta de estoque baixo.
- Testes unitários de regras de domínio e validadores com xUnit.
- `DatabaseSeeder` idempotente para ambiente de desenvolvimento.

### Fora do Escopo nesta Semana (Previsto para a Sprint 2)
- Cadastro/login de usuários, autenticação JWT e controle de acesso por perfil (RBAC — Admin/Operador).
- Vínculo de `UserId` nas movimentações de estoque.
- Endpoint consolidado de relatório operacional por período.

---

## 2. Stack e Estrutura do Projeto
- **Runtime / Framework:** .NET 10 LTS (ASP.NET Core Web API com Controllers)
- **Banco de Dados:** PostgreSQL 17 (`postgres:17-alpine` via Docker Compose)
- **ORM:** Entity Framework Core + `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Validação:** `FluentValidation.DependencyInjectionExtensions`
- **Documentação Interativa:** OpenAPI nativo + `Scalar.AspNetCore` (`/scalar/v1`)
- **Testes:** xUnit (`tests/FleetStock.UnitTests`)

### Organização de Pastas (`src/FleetStock.Api`)
- `Controllers/` — Recepção de requests, validação de entrada, roteamento e retorno de status HTTP (consomem apenas interfaces de `Services`).
- `DTOs/` — Contratos de entrada e saída usando `record` (nunca expor entidades do EF Core).
- `Validators/` — Validadores FluentValidation.
- `Services/` — Interfaces (`I*Service`) e implementações de casos de uso, regras de aplicação e mapeamento DTO <-> Entidade (consomem apenas interfaces de `Repositories`, sem depender diretamente do `AppDbContext`).
- `Repositories/` — Interfaces (`I*Repository`) e implementações com EF Core responsáveis por consultas, filtros, paginação, persistência e controle transacional sobre o `AppDbContext` (ex.: `IProductRepository`/`ProductRepository`, `IStockMovementRepository`/`StockMovementRepository`).
- `Domain/Entities/` — Entidades e regras de domínio (ex.: `Product.ApplyMovement`).
- `Domain/Enums/` — Enums de domínio (ex.: `MovementType`).
- `Domain/Exceptions/` — Exceções de domínio tipadas.
- `Infrastructure/Persistence/` — `AppDbContext`, `IEntityTypeConfiguration<T>`, migrations e `DatabaseSeeder`.
- `Infrastructure/ExceptionHandling/` — `IExceptionHandler` global.

### Padrão Arquitetural (`Controllers -> Services -> Repositories`)
- **Fluxo de Dependências:** `Controller -> IService -> IRepository -> AppDbContext`.
- **Isolamento do Banco de Dados:** Os `Services` não injetam nem acessam `AppDbContext` diretamente; toda consulta, filtro, paginação e operação de persistência fica encapsulada em `Repositories/`.
- **Injeção de Dependência:** Cada repositório e serviço é exposto por interface (`IProductRepository`, `IStockMovementRepository`, `IProductService`, `IStockMovementService`, etc.) e registrado com tempo de vida `Scoped` no `Program.cs`.
- **Consultas Somente Leitura:** Queries de leitura (listagens paginadas, busca por ID sem edição, histórico de movimentações e alerta de estoque baixo) devem aplicar `.AsNoTracking()` dentro dos repositórios.
- **Transações ACID:** Operações atômicas envolvendo mais de uma escrita no banco (como `POST /api/movements`) devem ter a transação (`BeginTransactionAsync`) coordenada na camada de repositório/persistência (via método transacional no repositório ou abstração dedicada como `IUnitOfWork`), preservando o desacoplamento dos `Services`.

---

## 3. Modelagem de Dados

### 3.1 Entidade `Product`
| Campo | Tipo C# | Restrições / Observações |
| :--- | :--- | :--- |
| `Id` | `Guid` | Chave primária (PK) |
| `Sku` | `string` | Obrigatório, max 50, **índice único (`IsUnique()`)**, sem espaços |
| `Name` | `string` | Obrigatório, max 150, mínimo 3 caracteres |
| `Category` | `string` | Obrigatório, max 80 |
| `MinimumStock` | `int` | Obrigatório, `>= 0` |
| `CurrentStock` | `int` | Obrigatório, `>= 0` (alterado apenas via movimentações após o cadastro) |
| `IsActive` | `bool` | Padrão `true` (usado para *soft delete*) |
| `CreatedAt` | `DateTimeOffset` | Data/hora UTC de criação |
| `UpdatedAt` | `DateTimeOffset` | Data/hora UTC da última atualização |

### 3.2 Entidade `StockMovement`
| Campo | Tipo C# | Restrições / Observações |
| :--- | :--- | :--- |
| `Id` | `Guid` | Chave primária (PK) |
| `ProductId` | `Guid` | Chave estrangeira (FK) para `Product.Id` com **`DeleteBehavior.Restrict`** |
| `Type` | `MovementType` | Enum: `In` (Entrada) ou `Out` (Saída) |
| `Quantity` | `int` | Obrigatório, `> 0` |
| `Reason` | `string` | Obrigatório, max 300 |
| `CreatedAt` | `DateTimeOffset` | Data/hora UTC da movimentação |

### Relacionamentos e Integridade
- Um `Product` possui muitas `StockMovement` (`1:N`).
- `DeleteBehavior.Restrict` impede a exclusão física de produtos que possuam histórico de movimentações.
- Configurações de mapeamento isoladas em classes `IEntityTypeConfiguration<Product>` e `IEntityTypeConfiguration<StockMovement>`.

---

## 4. Regras de Negócio Críticas
1. **Unicidade de SKU:** Não é permitido cadastrar ou atualizar um produto com um `Sku` já existente no banco (`409 Conflict`).
2. **Proteção de Saldo no CRUD:** O endpoint `PUT /api/products/{id}` atualiza apenas dados cadastrais (`Sku`, `Name`, `Category`, `MinimumStock`). O campo `CurrentStock` **nunca** é editado diretamente pelo `PUT` — toda alteração de saldo deve passar por `POST /api/movements`.
3. **Soft Delete:** `DELETE /api/products/{id}` não remove o registro do banco; apenas define `IsActive = false` e atualiza `UpdatedAt`.
4. **Movimentação Atômica (ACID):** O registro de `StockMovement` e a atualização de `Product.CurrentStock` + `Product.UpdatedAt` devem ocorrer dentro de uma transação explícita (`BeginTransactionAsync`) coordenada pela camada de repositório/persistência (sem acoplar o `StockMovementService` diretamente ao `AppDbContext`).
5. **Bloqueio de Saldo Negativo:** Em movimentações do tipo `Out`, se `Quantity > product.CurrentStock`, a operação é abortada com `409 Conflict` e nenhuma movimentação órfã pode ser persistida.
6. **Produto Inativo e Quantidade Inválida:** Não é permitido movimentar produtos com `IsActive == false` nem registrar movimentações com `Quantity <= 0`.
7. **Alerta de Estoque Baixo:** Considera-se em alerta todo produto ativo onde `CurrentStock <= MinimumStock`, ordenado pelo maior déficit (`MinimumStock - CurrentStock`) primeiro.

---

## 5. Contrato de Endpoints

### 5.1 Healthcheck
- **`GET /health`**
  - **200 OK:** `{ "status": "Healthy" }`

### 5.2 Produtos (`/api/products`)
- **`POST /api/products`**
  - **Body (`CreateProductRequest`):** `{ "sku", "name", "category", "minimumStock", "initialStock" }`
  - **Respostas:** `201 Created` (`ProductResponse` + header `Location`), `400 Bad Request` (validação), `409 Conflict` (SKU duplicado).
- **`GET /api/products`**
  - **Query Params:** `page` (default `1`), `pageSize` (default `10`), `search` (opcional — filtra por nome ou SKU), `category` (opcional).
  - **Comportamento:** Apenas produtos ativos (`IsActive == true`), consulta somente leitura (`.AsNoTracking()`).
  - **Respostas:** `200 OK` (`PagedResponse<ProductResponse>` com `Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`).
- **`GET /api/products/{id}`**
  - **Respostas:** `200 OK` (`ProductResponse`), `404 Not Found`.
- **`PUT /api/products/{id}`**
  - **Body (`UpdateProductRequest`):** `{ "sku", "name", "category", "minimumStock" }`
  - **Respostas:** `200 OK` (`ProductResponse`), `400 Bad Request`, `404 Not Found`, `409 Conflict` (SKU duplicado).
- **`DELETE /api/products/{id}`**
  - **Comportamento:** Soft delete (`IsActive = false`).
  - **Respostas:** `204 No Content`, `404 Not Found`.
- **`GET /api/products/low-stock`**
  - **Comportamento:** Lista produtos ativos com `CurrentStock <= MinimumStock`, ordenados pelo maior déficit primeiro.
  - **Respostas:** `200 OK` (lista de `ProductResponse`).

### 5.3 Movimentações (`/api/movements`)
- **`POST /api/movements`**
  - **Body (`CreateStockMovementRequest`):** `{ "productId", "type", "quantity", "reason" }`
  - **Respostas:** `201 Created` (`StockMovementResponse`), `400 Bad Request`, `404 Not Found` (produto inexistente), `409 Conflict` (saldo insuficiente ou produto inativo).
- **`GET /api/movements`**
  - **Query Params:** `productId` (opcional), `type` (opcional), `from` (opcional), `to` (opcional), `page` (default `1`), `pageSize` (default `20`).
  - **Comportamento:** Ordenado do mais recente para o mais antigo (`CreatedAt DESC`), com `.AsNoTracking()`.
  - **Respostas:** `200 OK` (`PagedResponse<StockMovementResponse>`).

---

## 6. Validações (FluentValidation)
- **`CreateProductRequest`:**
  - `Sku`: obrigatório, sem espaços em branco, máximo 50 caracteres.
  - `Name`: obrigatório, entre 3 e 150 caracteres.
  - `Category`: obrigatório, máximo 80 caracteres.
  - `MinimumStock`: `>= 0`.
  - `InitialStock`: `>= 0`.
- **`UpdateProductRequest`:**
  - Mesmas regras de `Sku`, `Name`, `Category` e `MinimumStock`.
- **`CreateStockMovementRequest`:**
  - `ProductId`: obrigatório (`!= Guid.Empty`).
  - `Type`: valor válido do enum `MovementType`.
  - `Quantity`: `> 0`.
  - `Reason`: obrigatório, máximo 300 caracteres.

---

## 7. Tratamento Global de Erros (RFC 9457 — ProblemDetails)
Implementar `IExceptionHandler` global mapeando exceções de domínio sem vazar stack traces em produção:
- `NotFoundException` -> **`404 Not Found`**
- `DuplicateSkuException` -> **`409 Conflict`**
- `InsufficientStockException` -> **`409 Conflict`**
- Erros de validação / regra de entrada inválida -> **`400 Bad Request`**
- Exceções não tratadas -> **`500 Internal Server Error`** (mensagem genérica em produção)

---

## 8. Testes Unitários (`FleetStock.UnitTests`)
Usar **xUnit** seguindo o padrão **AAA** (*Arrange, Act, Assert*), com 8 a 10 testes cobrindo:
1. `Product.ApplyMovement` — Entrada (`In`) válida aumenta `CurrentStock`.
2. `Product.ApplyMovement` — Saída (`Out`) válida reduz `CurrentStock`.
3. `Product.ApplyMovement` — Saída maior que `CurrentStock` lança `InsufficientStockException` e preserva o saldo original.
4. `Product.ApplyMovement` — Quantidade `<= 0` é rejeitada.
5. `Product.ApplyMovement` — Produto inativo (`IsActive == false`) rejeita movimentação.
6. `CreateProductRequestValidator` — Rejeita SKU vazio ou com espaços.
7. `CreateProductRequestValidator` — Rejeita nome com menos de 3 caracteres.
8. `CreateProductRequestValidator` — Rejeita `MinimumStock < 0` ou `InitialStock < 0`.
9. `CreateProductRequestValidator` — Aceita payload válido.

> **Testabilidade com Repositories:** Como os `Services` dependem das interfaces `I*Repository` em vez de `AppDbContext`, casos de uso de aplicação também podem ser cobertos por testes unitários isolados usando mocks/fakes dos repositórios.

---

## 9. Seed de Desenvolvimento (`DatabaseSeeder`)
- Localizado em `Infrastructure/Persistence/` e executado **apenas** quando `app.Environment.IsDevelopment()`.
- **Idempotente:** só insere dados se a tabela `Products` estiver vazia (verificando via `IProductRepository` ou `AppDbContext` na própria camada de persistência, sem acoplar a carga inicial aos `Services`).
- Popula **10 produtos realistas de frota** (ex.: filtros de óleo, filtros de ar, pneus, pastilhas de freio, correias, óleo de motor, baterias, palhetas) e movimentações iniciais de exemplo (incluindo itens abaixo do estoque mínimo para testar `/api/products/low-stock`).