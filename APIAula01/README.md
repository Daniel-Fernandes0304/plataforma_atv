# API de Streaming (P2)

API REST em ASP.NET Core (.NET 10) com Entity Framework Core e SQLite.
Catálogo de séries, em que cada série tem muitos episódios (1:N).

Camadas: `Controller -> Service -> Repository -> AppDbContext -> SQLite`

## Como executar

1. Abra `APIAula01.sln` no Visual Studio.
2. No Console do Gerenciador de Pacotes, rode `Update-Database` (cria o `streaming.db` com dados iniciais).
3. Execute com F5 e use o Swagger ou o arquivo `APIAula01.http`.
