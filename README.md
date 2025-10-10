
# Documentação Técnica da API de Médias

## 1. Visão Geral

Esta documentação fornece um guia técnico completo para a API de Médias, uma aplicação ASP.NET Core projetada para ajudar estudantes a gerenciar e prever suas notas acadêmicas. A API permite que os usuários cadastrem cursos, definam métodos de cálculo de média personalizados, registrem suas notas e simulem cenários para alcançar a nota de corte desejada.

### 1.1. Propósito

O objetivo principal da API é oferecer uma ferramenta flexível e poderosa para o acompanhamento de desempenho acadêmico. Em vez de usar métodos de cálculo genéricos, a API permite que o usuário defina a fórmula exata usada em seu curso, por mais complexa que seja. Isso possibilita projeções precisas e ajuda os estudantes a entenderem exatamente o que precisam fazer para serem aprovados.

### 1.2. Tecnologias Utilizadas

A API é construída com um conjunto de tecnologias modernas e robustas:

- **Backend:** ASP.NET Core 8.0
- **Linguagem:** C#
- **Banco de Dados:** MySQL (gerenciado via Entity Framework Core)
- **Autenticação:** JSON Web Tokens (JWT)
- **Containerização:** Docker e Docker Compose
- **Mapeamento Objeto-Relacional (ORM):** Entity Framework Core 8.0
- **Mapeamento de Objetos:** AutoMapper
- **Testes (implícito):** A estrutura do projeto inclui arquivos de teste, sugerindo o uso de frameworks como xUnit ou NUnit.

## 2. Guia de Início Rápido

Para configurar e executar o projeto localmente, é recomendado o uso de Docker, que simplifica a configuração do ambiente e do banco de dados.

### 2.1. Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/)
- [Docker Compose](https://docs.docker.com/compose/install/)

### 2.2. Configuração e Execução

1.  **Clone o repositório:**
    ```bash
    git clone <url-do-repositorio>
    cd dotNet_MediasAPI
    ```

2.  **Inicie os containers:**
    O arquivo `docker-compose.yml` orquestra a inicialização da API e do banco de dados MySQL.

    ```bash
    docker-compose up --build
    ```

    Este comando irá:
    - Construir a imagem Docker da API a partir do `Dockerfile`.
    - Iniciar um container para a API, expondo a porta `5205` no host.
    - Iniciar um container para o banco de dados MySQL, expondo a porta `3307` no host.
    - Criar um volume (`mysql_data`) para persistir os dados do banco de dados.

3.  **Acesse a API:**
    - A API estará disponível em `http://localhost:5205`.
    - A documentação interativa do Swagger pode ser acessada em `http://localhost:5205/swagger`.

### 2.3. Arquivo `dotNet_MediasAPI.http`

O projeto inclui um arquivo `dotNet_MediasAPI.http` com exemplos de requisições para todos os endpoints. Você pode usá-lo com a extensão [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) do VS Code para interagir com a API de forma fácil e rápida.

**Como usar:**

1.  **Registre um usuário:** Envie a requisição `POST /api/users/create`.
2.  **Faça login:** Envie a requisição `POST /api/auth/login` com as credenciais do usuário criado.
3.  **Copie o token:** O token JWT retornado no login deve ser copiado.
4.  **Cole o token:** Cole o token na variável `@token` no topo do arquivo `dotNet_MediasAPI.http`.
5.  **Execute outras requisições:** Agora você pode executar qualquer outra requisição que exija autenticação.

## 3. Estrutura do Projeto

O projeto segue uma arquitetura em camadas, separando responsabilidades para promover a organização, manutenibilidade e testabilidade do código.

```
/
├── Authentication/      # Configuração da autenticação JWT.
├── Controllers/         # Controladores da API (endpoints HTTP).
├── Data/                # DbContext do Entity Framework.
├── Dtos/                # Data Transfer Objects (objetos para transferência de dados).
├── Exceptions/          # Classes de exceções customizadas e filtro global.
├── Mappings/            # Perfis de mapeamento do AutoMapper.
├── Migrations/          # Migrações do banco de dados geradas pelo EF Core.
├── models/              # Entidades do domínio (tabelas do banco de dados).
├── Properties/          # Configurações de inicialização do projeto.
├── Services/
│   ├── Implementations/ # Implementações concretas das regras de negócio.
│   └── Interfaces/      # Interfaces que definem os contratos dos serviços.
├── appsettings.json     # Configurações da aplicação.
├── docker-compose.yml   # Orquestração dos containers Docker.
├── Dockerfile           # Definição do container da API.
└── Program.cs           # Ponto de entrada da aplicação e registro de serviços.
```

## 4. Modelos de Dados (`models/`)

As entidades representam as tabelas no banco de dados. Elas são a base da aplicação e definem a estrutura dos dados.

### `User.cs`

Representa um usuário do sistema.

- `Id`: Chave primária.
- `Name`: Nome do usuário.
- `Email`: E-mail do usuário (único).
- `PasswordHash`: Hash da senha do usuário.
- `Courses`: Coleção de cursos associados a este usuário.

### `Course.cs`

Representa um curso ou disciplina.

- `Id`: Chave primária.
- `UserId`: Chave estrangeira para `User`.
- `Name`: Nome do curso (ex: "Cálculo I").
- `AverageMethod`: A fórmula para calcular a média (ex: `(P1 + P2) / 2`).
- `CutOffGrade`: A nota mínima para aprovação.
- `Projections`: Coleção de projeções de notas para este curso.

### `Projection.cs`

Representa uma simulação ou projeção de notas para um curso.

- `Id`: Chave primária.
- `CourseId`: Chave estrangeira para `Course`.
- `Name`: Nome da projeção (ex: "Cenário Otimista").
- `FinalGrade`: A média final calculada para esta projeção.
- `Assessments`: Coleção de avaliações (notas) nesta projeção.

### `Assessment.cs`

Representa uma avaliação específica dentro de uma projeção.

- `Id`: Chave primária.
- `ProjectionId`: Chave estrangeira para `Projection`.
- `Identifier`: O nome da avaliação (ex: "P1", "T").
- `Grade`: A nota obtida (0 se ainda não foi feita).
- `MaxValue`: A nota máxima possível para esta avaliação (padrão 10.0).
- `RequiredGrade`: A nota necessária nesta avaliação para atingir a `CutOffGrade` do curso.
- `Fixed`: Um booleano que indica se a nota já foi inserida e, portanto, é fixa.

### Relacionamentos

- `User` 1 -> N `Course`
- `Course` 1 -> N `Projection`
- `Projection` 1 -> N `Assessment`

As exclusões são configuradas em cascata (`OnDelete(DeleteBehavior.Cascade)`), o que significa que, por exemplo, ao deletar um `User`, todos os seus `Courses` (e consequentemente `Projections` e `Assessments`) também serão deletados.

## 5. Autenticação (`Authentication/` e `AuthController.cs`)

A API utiliza **JSON Web Tokens (JWT)** para proteger seus endpoints.

### Fluxo de Autenticação

1.  **Registro:** Um novo usuário é criado via `POST /api/users/create`. A senha fornecida é "hasheada" usando `IPasswordHasher<User>` antes de ser salva no banco.
2.  **Login:** O usuário envia seu e-mail e senha para `POST /api/auth/login`.
3.  **Verificação:** A API busca o usuário pelo e-mail e verifica se a senha fornecida corresponde ao hash armazenado.
4.  **Geração do Token:** Se as credenciais estiverem corretas, um token JWT é gerado pelo método `GenerateJwtToken`. O token contém *claims* (informações) sobre o usuário, como seu `Id` e `Email`.
5.  **Retorno do Token:** O token é retornado ao cliente.
6.  **Acesso a Rotas Protegidas:** Para acessar endpoints protegidos (marcados com `[Authorize]`), o cliente deve incluir o token no cabeçalho `Authorization` de cada requisição, no formato `Bearer <token>`.

O método de extensão `AddJwtAuthentication` em `JwtAuthenticationExtension.cs` configura o middleware de autenticação JWT, lendo as configurações (`SecretKey`, `Issuer`, `Audience`) do `appsettings.json`.

## 6. Tratamento de Erros (`Exceptions/`)

A API possui um sistema de tratamento de erros centralizado através de um filtro de exceção global (`GlobalExceptionFilter.cs`). Isso garante que os erros sejam tratados de forma consistente e que respostas de erro padronizadas sejam enviadas ao cliente.

### Exceções Customizadas

-   `NotFoundArgumentException`: Lançada quando um recurso específico (como um usuário ou curso) não é encontrado. Resulta em um **HTTP 404 Not Found**.
-   `DataIntegrityException`: Lançada ao tentar criar um recurso que viola uma restrição de unicidade (ex: e-mail ou nome de curso já existente). Resulta em um **HTTP 400 Bad Request**.
-   `ArgumentException`: Usada para erros de validação de argumentos gerais. Resulta em um **HTTP 400 Bad Request**.

### `StandardError.cs`

Todas as respostas de erro seguem o formato definido pela classe `StandardError`, que inclui:

- `Timestamp`: Data e hora do erro.
- `StatusCode`: O código de status HTTP.
- `Error`: A mensagem de erro.
- `Path`: O endpoint onde o erro ocorreu.

## 7. Mapeamento de Objetos (`Mappings/`)

O **AutoMapper** é utilizado para mapear as entidades do domínio (`models`) para Data Transfer Objects (`Dtos`). Isso desacopla a camada de API da camada de dados, permitindo que a estrutura dos objetos retornados pela API seja diferente da estrutura das tabelas do banco de dados.

O arquivo `MappingProfile.cs` define os mapeamentos, como:

- `CreateMap<User, UserDTO>().ReverseMap();`: Mapeia a entidade `User` para `UserDTO` e vice-versa.
- Mapeamentos mais complexos, como o de `Projection` para `ProjectionDTO`, podem incluir lógica customizada para popular campos específicos (ex: `CourseName`).

## 8. Lógica de Negócio (Serviços)

A camada de serviços (`Services/`) contém a maior parte da lógica de negócio da aplicação. A arquitetura usa injeção de dependência com interfaces para desacoplar os componentes.

### `UserServiceImpl.cs`

- Gerencia o CRUD de usuários.
- Lida com a lógica de criação de usuário, incluindo o hashing de senhas.

### `CourseServiceImpl.cs`

- Gerencia o CRUD de cursos.
- Ao criar um novo curso, chama `ProjectionServiceImpl` para criar uma projeção padrão.
- Ao atualizar o método de cálculo (`AverageMethod`), deleta todas as projeções existentes e cria uma nova, pois a base de cálculo mudou.

### `ProjectionServiceImpl.cs`

- Gerencia o CRUD de projeções.
- Ao criar uma projeção, chama `AssessmentServiceImpl` para popular as avaliações com base no `AverageMethod` do curso.

### `AssessmentServiceImpl.cs`

- Lida com a inserção de notas.
- Quando uma nota é inserida (`InsertGrade`):
    1. A nota é salva e a avaliação é marcada como `Fixed = true`.
    2. `CalculateFinalGradeImpl` é chamado para recalcular a média final da projeção.
    3. `CalculateRequiredGradeImpl` é chamado para recalcular as notas necessárias nas avaliações restantes.

### O Coração do Cálculo: A Lógica de Médias

A funcionalidade mais complexa da API é a sua capacidade de interpretar uma fórmula de média customizada, calcular a nota final e determinar a nota necessária para a aprovação.

#### Passo 1: `IdentifiersDefinitionImpl.cs`

- **O que faz:** Extrai os identificadores das avaliações (ex: "P1", "P2") da string `AverageMethod` usando Regex.
- **Como:** Para cada identificador encontrado, cria uma nova entidade `Assessment` associada à projeção. Se a avaliação tiver um valor máximo especificado (ex: `P1[8]`), ele também é extraído e salvo.

#### Passo 2: `RegularExpressionProcessorImpl.cs` e `ConvertToPolishNotationReverseImpl.cs`

- **O que fazem:** Convertem a fórmula da média (notação infixa) para **Notação Polonesa Reversa (RPN)**.
- **Por que RPN?** RPN é uma forma de escrever expressões matemáticas que é muito mais fácil para um computador avaliar. Ela usa uma pilha e elimina a necessidade de parênteses e regras de precedência de operadores.
- **Exemplo:** A expressão `(A + B) * C` se torna `A B + C *` em RPN.
- **Como:**
    1. `RegularExpressionProcessorImpl` quebra a string `AverageMethod` em uma lista de tokens (números, operadores, identificadores).
    2. `ConvertToPolishNotationReverseImpl` implementa o **Algoritmo Shunting-yard** para converter a lista de tokens para RPN.

#### Passo 3: `CalculateFinalGradeImpl.cs`

- **O que faz:** Calcula a `FinalGrade` de uma projeção.
- **Como:**
    1. Pega a lista de tokens em RPN.
    2. Itera sobre os tokens usando uma pilha:
        - Se o token for um número ou um identificador de avaliação, seu valor é "empilhado".
        - Se o token for um operador (`+`, `*`, etc.), os dois últimos valores são "desempilhados", a operação é realizada e o resultado é "empilhado" de volta.
    3. Ao final, o único valor restante na pilha é a média final.

#### Passo 4: `CalculateRequiredGradeImpl.cs` e `SimulationImpl.cs`

- **O que fazem:** Calculam a `RequiredGrade` para as avaliações não realizadas.
- **Como:** Este é um processo iterativo de simulação.
    1. `CalculateRequiredGradeImpl` inicia um loop, testando diferentes valores para a "nota necessária". Ele começa com 0 e vai aumentando.
    2. Em cada iteração, ele chama `SimulationImpl.Simulate`.
    3. `SimulationImpl.Simulate` executa o mesmo algoritmo de cálculo de RPN de `CalculateFinalGradeImpl`, mas com uma diferença crucial: para qualquer avaliação que ainda não tenha uma nota (`Fixed == false`), ele usa o valor da "nota necessária" que está sendo testada na simulação atual.
    4. O loop em `CalculateRequiredGradeImpl` continua até que a média final simulada seja maior ou igual à `CutOffGrade` do curso.
    5. O valor da "nota necessária" que atingiu a meta é então salvo no campo `RequiredGrade` de todas as avaliações não realizadas.

## 9. Endpoints da API (Controladores)

A seguir, uma descrição detalhada dos endpoints disponíveis.

### `AuthController`

- **`POST /api/auth/login`**
    - **Descrição:** Autentica um usuário e retorna um token JWT.
    - **Corpo da Requisição:** `LogOnDTO` (`{ "email": "...", "password": "..." }`)
    - **Resposta (200 OK):** `{ "token": "..." }`
    - **Resposta (401 Unauthorized):** Se as credenciais forem inválidas.

### `UserController`

- **`POST /api/users/create`**
    - **Descrição:** Cria um novo usuário. Não requer autenticação.
    - **Corpo da Requisição:** `LogOnDTO` (`{ "name": "...", "email": "...", "password": "..." }`)
    - **Resposta (200 OK):** `UserDTO` do usuário criado.
    - **Resposta (400 Bad Request):** Se o e-mail já existir.

- **`GET /api/users/list`**
    - **Descrição:** Lista todos os usuários. Requer autenticação.
    - **Resposta (200 OK):** Uma lista de `UserDTO`.

- **`PATCH /api/users/update/name/{id}`**
    - **Descrição:** Atualiza o nome de um usuário.
    - **Corpo da Requisição:** `StringRequestDTO` (`{ "string": "Novo Nome" }`)
    - **Resposta (200 OK):** `UserDTO` do usuário atualizado.

- **`PATCH /api/users/update/email/{id}`**
    - **Descrição:** Atualiza o e-mail de um usuário.
    - **Corpo da Requisição:** `EmailUpdateDTO` (`{ "email": "novo@email.com" }`)
    - **Resposta (200 OK):** `UserDTO` do usuário atualizado.

- **`DELETE /api/users/delete/{id}`**
    - **Descrição:** Deleta um usuário e todos os seus dados associados.
    - **Resposta (200 OK):** `UserDTO` do usuário deletado.

### `CourseController`

- **`POST /api/users/{userId}/courses/create`**
    - **Descrição:** Cria um novo curso para o usuário especificado.
    - **Corpo da Requisição:** `RequestCourseDTO` (`{ "name": "...", "averageMethod": "...", "cutOffGrade": ... }`)
    - **Resposta (201 Created):** `CourseDTO` do curso criado.

- **`GET /api/users/{userId}/courses/list`**
    - **Descrição:** Lista todos os cursos de um usuário.
    - **Resposta (200 OK):** Uma lista de `CourseDTO`.

- **`PATCH /api/users/{userId}/courses/update/name/{id}`**
    - **Descrição:** Atualiza o nome de um curso.
    - **Corpo da Requisição:** `StringRequestDTO`.
    - **Resposta (200 OK):** `CourseDTO` atualizado.

- **`PATCH /api/users/{userId}/courses/update/method/{id}`**
    - **Descrição:** Atualiza o método de cálculo de um curso. **Atenção:** Isso deletará todas as projeções existentes.
    - **Corpo da Requisição:** `StringRequestDTO`.
    - **Resposta (200 OK):** `CourseDTO` atualizado.

- **`PATCH /api/users/{userId}/courses/update/cutoffgrade/{id}`**
    - **Descrição:** Atualiza a nota de corte de um curso.
    - **Corpo da Requisição:** `DoubleRequestDTO` (`{ "value": ... }`).
    - **Resposta (200 OK):** `CourseDTO` atualizado.

- **`DELETE /api/users/{userId}/courses/delete/{id}`**
    - **Descrição:** Deleta um curso.
    - **Resposta (200 OK):** `CourseDTO` do curso deletado.

### `ProjectionController`

- **`POST /api/courses/{courseId}/projections/create`**
    - **Descrição:** Cria uma nova projeção para um curso.
    - **Corpo da Requisição:** `StringRequestDTO` com o nome da projeção.
    - **Resposta (201 Created):** `ProjectionDTO` da projeção criada.

- **`GET /api/courses/{courseId}/projections/list`**
    - **Descrição:** Lista todas as projeções de um curso.
    - **Resposta (200 OK):** Uma lista de `ProjectionDTO`.

- **`DELETE /api/courses/{courseId}/projections/delete/{id}`**
    - **Descrição:** Deleta uma projeção específica.
    - **Resposta (200 OK):** `ProjectionDTO` da projeção deletada.

- **`DELETE /api/courses/{courseId}/projections/delete/all`**
    - **Descrição:** Deleta todas as projeções de um curso.
    - **Resposta (204 No Content):** Nenhuma resposta no corpo.

### `AssessmentController`

- **`PATCH /api/projections/{projectionId}/assessment/update/grade/{id}`**
    - **Descrição:** Insere ou atualiza a nota de uma avaliação específica.
    - **Corpo da Requisição:** `DoubleRequestDTO` com a nota.
    - **Resposta (200 OK):** `AssessmentDTO` da avaliação atualizada, com a `RequiredGrade` recalculada para as outras.

- **`GET /api/projections/{projectionId}/assessment/list`**
    - **Descrição:** Lista todas as avaliações de uma projeção.
    - **Resposta (200 OK):** Uma lista de `AssessmentDTO`.
