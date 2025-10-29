## MotoApi

### Requisitos implementados
- Health Checks em `/health`
- Versionamento de API (`v1`) com rotas `api/v{version}/...`
- Segurança via API Key (cabeçalho `X-Api-Key`)
- Endpoint com ML.NET em `POST /api/v1/ml/predict`
- Testes com xUnit (unitários e integração via WebApplicationFactory)

### Como executar
1. Configure a `ApiKey` em `appsettings.json` (valor padrão: `dev-secret-key-change-me`).
2. Opcional: ajuste a string de conexão Oracle em `appsettings.json`.
3. Execute a API:
```bash
dotnet run --project MotoApi.csproj
```
4. Acesse Swagger em `/swagger`.

### Autenticação por API Key
- Envie o cabeçalho `X-Api-Key: <sua-chave>` em todas as requisições (exceto `/health` e `/swagger`).

Exemplo (PowerShell):
```bash
curl -H "X-Api-Key: dev-secret-key-change-me" https://localhost:5001/api/v1/moto
```

### Endpoint ML.NET
- Rota: `POST /api/v1/ml/predict`
- Body de exemplo:
```json
{ "quilometragem": 45000, "anosUso": 4 }
```
- Resposta:
```json
{ "score": 5.1 }
```

### Executar testes
1. Restaure dependências e execute os testes:
```bash
dotnet test
```

Os testes incluem:
- Unitário: valida o comportamento relativo do score do endpoint de ML.NET.
- Integração: verifica `/health` (200) e a exigência de API Key nas rotas versionadas.


