# AutoRevisor

Projeto de exemplo: AutoRevisor (.docx only) - arquitetura limpa.

Requisitos

- .NET 7 SDK
- SQL Server ou LocalDB (ou use LocalDB para desenvolvimento)

Comandos úteis (PowerShell)

Restaurar e build

```powershell
dotnet restore
dotnet build
```

Migrations (instale dotnet-ef globalmente se necessário)

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial --project src/Infraestrutura/AutoRevisor.Infra.csproj --startup-project src/Apresentacao/AutoRevisor.Api/AutoRevisor.Api.csproj
dotnet ef database update --project src/Infraestrutura/AutoRevisor.Infra.csproj --startup-project src/Apresentacao/AutoRevisor.Api/AutoRevisor.Api.csproj
```

Rodar a API (Development)

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/Apresentacao/AutoRevisor.Api/AutoRevisor.Api.csproj
```

Testes

```powershell
dotnet test
```

Swagger

- Após iniciar a API em Development, abra `http://localhost:5000/swagger` para documentação.
- O Swagger inclui exemplos de erro 415 para upload e exemplos de resposta 200 para upload e export.

Configuração por ambiente

O projeto carrega automaticamente `appsettings.json` e `appsettings.{ENVIRONMENT}.json` onde `ASPNETCORE_ENVIRONMENT` define o ambiente (por exemplo `Development` ou `Production`). Edite `src/Apresentacao/AutoRevisor.Api/appsettings.Development.json` e `appsettings.Production.json` para configurar `ConnectionStrings:DefaultConnection` e `Cors:Origem` por ambiente.

Notas rápidas

- Upload aceita apenas `.docx`; o endpoint retorna 415 com JSON { "codigo", "mensagem" } para formatos não suportados (ex.: `.doc`).
- Exportação gera arquivo com nome formatado: `<nomeOriginal><hash>-revisado.docx` (nome sanitizado).
- Auditoria: ações importantes são logadas na tabela `AuditoriaLogs`.
