# Documentação Técnica - AppTransform

## Visão Geral
Aplicação ASP.NET Core 3.1 MVC para gerenciamento de pessoas com operações CRUD, utilizando Entity Framework Core e NHibernate para acesso a dados, SQLite como banco de dados e Serilog para logging.

## Arquitetura da Aplicação

### Framework Base
- **ASP.NET Core 3.1** - Framework web principal
- **MVC Pattern** - Padrão arquitetural Model-View-Controller

### Estrutura de Pastas
```
AppTransform/
├── Controllers/     # Controladores MVC
├── Data/           # Contextos de dados e helpers
├── Mappings/       # Mapeamentos do NHibernate
├── Models/         # Modelos de dados
├── Services/       # Serviços de negócio
├── Views/          # Views Razor
├── Database/       # Banco de dados SQLite
└── Logs/          # Arquivos de log
```

## Bibliotecas e Dependências

### 1. Microsoft.EntityFrameworkCore.Sqlite (v3.1.32)
**Propósito:** ORM principal para acesso a dados SQLite
**Uso no código:**
- `ApplicationDbContext` - Contexto principal do EF Core
- Operações CRUD no `HomeController` (Create, Edit, Delete)
- Configuração em `Startup.cs` com injeção de dependência

### 2. Microsoft.EntityFrameworkCore.Tools (v3.1.32)
**Propósito:** Ferramentas CLI para migrations e scaffolding
**Uso:** Geração de migrations e atualização do banco de dados

### 3. NHibernate.NetCore (v3.1.0)
**Propósito:** ORM alternativo para operações de consulta
**Uso no código:**
- `NHibernateHelper` - Configuração e gerenciamento de sessões
- `PersonService` - Implementação de operações de consulta
- `PersonMap` - Mapeamento da entidade Person
- Utilizado especificamente para operações de SELECT no método Index

### 4. System.Data.SQLite.Core (v1.0.118)
**Propósito:** Driver SQLite para NHibernate
**Uso:** Conectividade do NHibernate com banco SQLite

### 5. Serilog.AspNetCore (v3.4.0)
**Propósito:** Sistema de logging estruturado
**Uso no código:**
- Configuração em `Program.cs` com arquivo de log
- Logs em todas as rotas do `HomeController`
- Template: `log_transform_dd_mm_yyyy_hh_mm.txt`

## Modelos de Dados

### Person
```csharp
public class Person
{
    [Key] public int Id { get; set; }
    [Required][MaxLength(100)] public string Name { get; set; }
    [Required][MaxLength(150)][EmailAddress] public string Email { get; set; }
    [MaxLength(20)] public string Phone { get; set; }
    [MaxLength(50)] public string City { get; set; }
}
```

**Data Annotations utilizadas:**
- `[Key]` - Chave primária
- `[Required]` - Campos obrigatórios
- `[MaxLength]` - Limitação de caracteres
- `[EmailAddress]` - Validação de formato de email

## Acesso a Dados

### Dual ORM Strategy
A aplicação utiliza dois ORMs simultaneamente:

**Entity Framework Core:**
- Operações de escrita (Create, Update, Delete)
- Gerenciamento automático do banco de dados
- Validações e migrations

**NHibernate:**
- Operações de leitura (Select)
- Configuração manual de mapeamentos
- Utilizado no método Index para listagem

### Configuração do Banco
- **Banco:** SQLite
- **Localização:** `/Database/app.db`
- **Criação automática:** `Database.EnsureCreated()`

## Funcionalidades CRUD

### HomeController
- **Index** - Listagem usando NHibernate
- **Create** - Criação usando Entity Framework
- **Edit** - Edição usando Entity Framework  
- **Delete** - Exclusão usando Entity Framework

### Logging Implementado
Todos os métodos possuem logs estruturados:
- **LogInformation** - Operações normais
- **LogWarning** - Validações e registros não encontrados
- **LogError** - Páginas de erro

## Injeção de Dependência

### Serviços Registrados (Startup.cs)
```csharp
services.AddDbContext<ApplicationDbContext>();
services.AddScoped<IPersonService, PersonService>();
```

### Dependências do HomeController
- `ILogger<HomeController>` - Logging
- `ApplicationDbContext` - Entity Framework
- `IPersonService` - NHibernate operations

## Interface do Usuário

### Views Implementadas
- **Index.cshtml** - Grid responsivo com Bootstrap
- **Create.cshtml** - Formulário de criação
- **Edit.cshtml** - Formulário de edição

### Recursos Bootstrap
- Tabelas responsivas
- Botões estilizados
- Formulários com validação
- Layout responsivo

## Configurações

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

### Logging Configuration
- **Arquivo:** `/Logs/log_transform_dd_mm_yyyy_hh_mm.txt`
- **Formato:** Timestamp, nível, mensagem
- **Rotação:** Por execução da aplicação

## Considerações Técnicas

### Vantagens da Arquitetura
- **Flexibilidade:** Dois ORMs para diferentes necessidades
- **Logging completo:** Rastreabilidade total das operações
- **Validação robusta:** Data Annotations + ModelState
- **Interface moderna:** Bootstrap responsivo

### Pontos de Atenção
- **Complexidade:** Manutenção de dois ORMs
- **Performance:** Overhead de configuração dupla
- **Sincronização:** Mapeamentos devem estar alinhados

## Execução e Deploy

### Pré-requisitos
- .NET Core 3.1 SDK
- Restauração de pacotes NuGet

### Comandos
```bash
dotnet restore
dotnet build
dotnet run
```

### Estrutura de Arquivos Gerados
- `/Database/app.db` - Banco SQLite
- `/Logs/log_transform_*.txt` - Arquivos de log