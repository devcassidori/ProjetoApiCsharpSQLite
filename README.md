# Store Solution — API e Cliente Desktop

## Tecnologias

- ASP.NET Core 8
- Entity Framework Core
- SQLite
- WinForms (cliente desktop)
- HttpClient
- Swagger

---

## Estrutura do repositório

- `StoreApi/` — API REST 
- `DesktopClient/` — aplicativo WinForms
- `StoreSolution.slnx` — solução que referencia os dois projetos

---

## Como executar (rápido)

1) Clonar o repositório

```bash
git clone https://github.com/devcassidori/ProjetoApiCsharpSQLite
cd ProjetoApiCsharpSQLite
```

2) Build e execução apenas da API (recomendado no macOS)

```bash
dotnet build StoreApi/StoreApi.csproj
dotnet run --project StoreApi/StoreApi.csproj
```

Após `dotnet run` a API ficará disponível em `https://localhost:7132` (Swagger em `/swagger`).

3) Build da solução completa (requer Windows para o WinForms)

```bash
dotnet build StoreSolution.slnx
```

Se estiver em macOS e quiser apenas validar a API, ignore o `DesktopClient` ou construa somente o projeto da API conforme passo 2.

---

## Banco de Dados

Usa SQLite via Entity Framework Core. O arquivo local gerado é `database.db`.

---

## Endpoints / Swagger

- Swagger UI: `https://localhost:7132/swagger`

---

## Árvore de arquivos do projeto

```
ProjetoApiCsharpSQLite/
├─ .gitattributes
├─ .gitignore
├─ README.md
├─ StoreSolution.slnx
├─ StoreApi/
│  ├─ StoreApi.csproj
│  ├─ Program.cs
│  ├─ Data/
│  │  └─ AppDbContext.cs
│  ├─ Controllers/
│  │  ├─ ProdutosController.cs
│  │  └─ CategoriasController.cs
│  ├─ Models/
│  │  ├─ Produto.cs
│  │  └─ Categoria.cs
│  └─ DTOs/
│     └─ ProdutoDTO.cs
├─ DesktopClient/
│  ├─ DesktopClient.csproj
│  ├─ Program.cs
│  ├─ Form1.cs
│  ├─ Form1.Designer.cs
│  ├─ ProdutoDTO.cs
│  └─ CategoriaDTO.cs
```

