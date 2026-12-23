# GestaoOsAPI

API REST para gerenciamento de Ordens de Serviço (OS), feita em C# com ASP.NET Core 8, Entity Framework Core e Oracle Autonomous Database.

Começou como projeto do curso Programador de Sistemas do Senac São Paulo, em dupla com [Carlos Eduardo Gomes](https://github.com/carlitos9087). Eu fiz o back-end, a infraestrutura, o deploy e o [front-end web atual](https://github.com/JoaoVGomees/gerenciador-de-ordens-de-servico-front), no ar em [os.joaovgomes.com.br](https://os.joaovgomes.com.br). Ele fez a primeira versão do front-end web e o cliente desktop em Windows Forms.

| | Endereço |
|---|---|
| Sistema no ar | https://os.joaovgomes.com.br |
| Swagger em produção | https://api-os.joaovgomes.com.br/swagger |
| Código do front-end | [gerenciador-de-ordens-de-servico-front](https://github.com/JoaoVGomees/gerenciador-de-ordens-de-servico-front) |

## O que o sistema faz

Uma OS é criada pelo emitente, assinada pelos três setores (Qualidade, Engenharia e Produção) e validada pelo administrador.

```text
AguardandoAssinaturas → AguardandoValidacao → Concluida
```

O administrador pode cancelar a OS em qualquer etapa antes da conclusão (`Cancelada`).

| Perfil | O que faz |
|---|---|
| Emitente | Cria a OS e acompanha o andamento |
| Gerente | Assina as OSs do seu setor |
| Administrador | Conclui ou cancela OSs e gerencia usuários |
| Executante | Consulta as OSs |

## Tecnologias

- .NET 8 e ASP.NET Core Web API
- Entity Framework Core 8
- Oracle Autonomous Database, com conexão por Wallet (mTLS)
- JWT para autenticação e BCrypt para hash de senhas
- Swagger (Swashbuckle)
- Docker, Docker Compose e Nginx
- GitHub Actions para deploy na VPS

## Autenticação

1. `POST /auth/login` devolve um token JWT, válido por 30 minutos.
2. As demais rotas exigem o header `Authorization: Bearer {token}`.
3. Quem faz cada ação é sempre o usuário do token. Ids de usuário enviados no corpo são ignorados.

## Endpoints

### Usuários

| Método | Rota | Descrição |
|---|---|---|
| POST | `/auth/login` | Faz login e devolve o token e os dados do usuário |
| GET | `/usuarios` | Lista os usuários |
| GET | `/usuarios/{id}` | Busca por ID |
| GET | `/usuarios/email?email=` | Busca por e-mail |
| GET | `/usuarios/gerentes/{setor}` | Lista os usuários de um setor |
| POST | `/usuarios` | Cria um usuário (Administrador) |
| PUT | `/usuarios/{id}` | Atualiza um usuário (Administrador) |
| DELETE | `/usuarios/{id}` | Remove um usuário (Administrador) |

### Ordens de Serviço

| Método | Rota | Descrição |
|---|---|---|
| GET | `/osc` | Lista todas |
| GET | `/osc/{id}` | Busca por ID |
| GET | `/osc/emitente/{id}` | Lista as criadas por um emitente |
| GET | `/osc/gerente/{id}` | Lista as pendentes de assinatura do setor do gerente |
| POST | `/osc` | Cria uma OS (Emitente ou Administrador) |
| POST | `/osc/{id}/assinar` | Assina pelo setor do usuário (Gerente) |
| PUT | `/osc/{id}/concluir` | Conclui, depois das três assinaturas (Administrador) |
| PUT | `/osc/{id}/cancelar` | Cancela (Administrador) |
| DELETE | `/osc/{id}` | Remove uma OS (Administrador ou Gerente do setor dela) |

## Como rodar localmente

Você precisa do SDK do .NET 8 e de um banco Oracle. No Autonomous Database, baixe também a Wallet.

1. Clone o repositório:

```bash
git clone https://github.com/JoaoVGomees/Gerenciador-De-Ordens-De-Servico.git
cd Gerenciador-De-Ordens-De-Servico/GestaoOscAPI/GestaoOscAPI
```

2. Crie o arquivo `appsettings.Development.json` nessa pasta:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "User Id=SEU_USUARIO;Password=SUA_SENHA;Data Source=SEU_DATA_SOURCE"
  },
  "Jwt": {
    "Key": "SUA_CHAVE_COM_PELO_MENOS_32_CARACTERES",
    "Issuer": "GestaoOscAPI",
    "Audience": "GestaoOscAPIUsers"
  }
}
```

Esse arquivo e a Wallet estão no `.gitignore` e nunca devem ser commitados.

3. Crie as tabelas e suba a API:

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
dotnet ef database update
dotnet run --launch-profile https
```

O Swagger abre em `https://localhost:7188/swagger`.

## Deploy

Cada push na `main` dispara o GitHub Actions, que entra na VPS por SSH, atualiza o código, gera a imagem Docker e reinicia o container. O Nginx fica na frente como proxy reverso.

Em produção, as credenciais vêm de variáveis de ambiente e a Wallet é montada como volume somente leitura, fora da imagem.

| Variável | Uso |
|---|---|
| `DB_CONNECTION` | Conexão com o Oracle |
| `JWT_KEY` | Chave de assinatura do token |
| `JWT_ISSUER` | Emissor do token |
| `JWT_AUDIENCE` | Audiência do token |

O Oracle Always Free desliga o banco depois de 7 dias sem uso. Para evitar isso, o `ManterBancoAtivoService` faz uma consulta leve quando a API sobe e a cada 12 horas. O resultado aparece no `docker logs` como `Keep-alive`.

## Estrutura

```text
GestaoOscAPI/GestaoOscAPI/
├── Controllers/    rotas da API
├── Services/       regras de negócio e geração do token
├── Repositories/   acesso ao banco
├── Models/         entidades, enums, requests e responses
├── Data/           contexto do Entity Framework
├── Swagger/        configuração e exemplos da documentação
└── Migrations/     migrations do Oracle
```
