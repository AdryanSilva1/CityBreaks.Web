 <h1 align="center">🏙️ CityBreaks.Web</h1>

<p align="center">
  Aplicação web para cadastro, gerenciamento e consulta de propriedades turísticas.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
  <img src="https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" />
  <img src="https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white" />
</p>

---

## 📖 Sobre

Projeto desenvolvido para o Teste de Performance DR4 (TP3), utilizando ASP.NET Core Razor Pages, Entity Framework Core e SQLite.

A aplicação permite consultar cidades e suas propriedades turísticas, cadastrar e editar propriedades, realizar exclusões lógicas e pesquisar registros por meio de filtros dinâmicos.

## 🛠️ Tecnologias

| Tecnologia | Utilização |
|---|---|
| C# / .NET 10 | Desenvolvimento da aplicação |
| ASP.NET Core Razor Pages | Páginas e formulários |
| Entity Framework Core | Acesso ao banco de dados |
| SQLite | Armazenamento dos dados |
| Bootstrap | Interface web |
| Visual Studio | Ambiente de desenvolvimento |
| Git / GitHub | Controle de versão |

## 📚 Exercícios

| Nº | Descrição | Status |
|:---:|---|:---:|
| 01 | Configuração do projeto e conexão com SQLite | ✅ |
| 02 | Criação da entidade Country e primeira migration | ✅ |
| 03 | Relacionamento entre países e cidades | ✅ |
| 04 | Criação da entidade Property | ✅ |
| 05 | Configuração das entidades com Fluent API | ✅ |
| 06 | Inserção de dados iniciais com Seed Data | ✅ |
| 07 | Serviço de consulta e listagem de cidades | ✅ |
| 08 | Consulta detalhada de cidades por nome | ✅ |
| 09 | Cadastro de propriedades via formulário | ✅ |
| 10 | Atualização com TryUpdateModelAsync | ✅ |
| 11 | Exclusão lógica com Soft Delete | ✅ |
| 12 | Consulta com filtros dinâmicos | ✅ |

## 📂 Estrutura do projeto

```text
CityBreaks.Web/
├── Data/
│   ├── Configurations/
│   └── CityBreaksContext.cs
├── Migrations/
├── Models/
│   ├── Country.cs
│   ├── City.cs
│   └── Property.cs
├── Pages/
├── Services/
│   ├── ICityService.cs
│   ├── CityService.cs
│   └── PropertyService.cs
├── wwwroot/
├── Program.cs
├── appsettings.json
└── README.md
```

## 🗃️ Banco de dados

O banco de dados possui três entidades principais:

```mermaid
erDiagram
    Country ||--o{ City : possui
    City ||--o{ Property : possui

    Country {
        int Id PK
        string CountryCode
        string CountryName
    }

    City {
        int Id PK
        string Name
        int CountryId FK
    }

    Property {
        int Id PK
        string Name
        decimal PricePerNight
        int CityId FK
        DateTime DeletedAt
    }
```

O banco SQLite é criado localmente pelas migrations e preenchido com os dados iniciais definidos nas configurações das entidades.

## 🚀 Como executar

### Pré-requisitos

- .NET 10 SDK
- Visual Studio ou ambiente compatível

### 1. Clonar o repositório

```bash
git clone https://github.com/AdryanSilva1/CityBreaks.Web.git
cd CityBreaks.Web
```

### 2. Restaurar as dependências

```bash
dotnet restore
```

### 3. Criar o banco de dados

No Console do Gerenciador de Pacotes do Visual Studio:

```powershell
Update-Database
```

Ou pelo terminal, com a ferramenta `dotnet-ef` instalada:

```bash
dotnet ef database update
```

### 4. Executar a aplicação

```bash
dotnet run
```

Acesse o endereço apresentado no terminal.

---

<p align="center">
  Desenvolvido por <strong>Adryan Silva</strong> | Instituto Infnet
</p>
