# FlowDesk Api RESTFul

O FlowDesk é um sistema de chamados para empresas que contratam técnicos para resolver falhas de serviços

## Funcionalidades
1. Criação, exclusão e modificação de chamados
2. Cargos definidos e suas permissões(Cliente, Técnico, Gestor e Administrador)
3. Técnico é atribuído no chamado para se tornar o responsável da resolução da falha
4. Gestor Atribui o Técnico ao chamado e pode listar os chamados das empresas no geral
5. Administrador possui capacidade de adicionar cargos e as demais permissões

## Tecnologias Utilizadas
1. C#
2. .NET 10
3. JWTBearer
4. xUnit
5. PostgreSQL
6. Identity
7. ASP.NET Core
8. Entity Framework Core
9. Swagger
10. Docker
11. Ollama LLM Local


## Arquitetura e Organização
- **Controllers**: Feita para organizar os controllers de cada parte das requisições(chamados, login, empresa e usuario);
- **Services**: Montagem do que cada endpoint retornará para evitar que as classes de controller fiquem muito volumoso e melhor tratamento de possiveis falhas;
- **DTOs**: Modelos de criação, exclusão, leitura e atribuição de técnicos;
- **Context**: Onde guarda o código de configuração do banco de dados ;
- **Modelos**: Modelos principais(Chamados, Usuarios, Empresa, etc...);
- **Exceptions**: Onde foi mantido as exceções personalizadas para um retorno de falha mais controlado;
- **LLM Local**: IA classifica a prioridade de chamados com base no prompt criado, caso falhe é salvo como média.
---
### Projeto de Testes do FlowDesk
- **ChamadoControllerTest.cs**: Onde reside todos os testes de integração relacionados aos endpoints do chamado;
- **CustomWebApplicationFactory.cs**: Parte do teste em que é feita do DbContext para uma variação de testes para criação de usuarios de testes com roles e autorizações;
- **TestAuthHandler.cs**: Onde é feito a mudança do JWT e o Schema de teste para tratamento do usuario de teste.

## Endpoints ChamadoController
| Endpoint | Método | Quem pode acessar |
|---|---|---|
| `/api/v1/chamado/listaChamado` | GET | Administrador, Gestor |
| `/api/v1/chamado/{id}/listarporid` | GET | Administrador, Gestor |
| `/api/v1/chamado/listaChamadoPorEmpresa` | GET | Administrador, Gestor |
| `/api/v1/chamado/publicaChamado` | POST | Qualquer usuário autenticado |
| `/api/v1/chamado/adicionaComentario` | POST | Gestor, Tecnico |
| `/api/v1/chamado/{id}/atribuirTecnico` | PATCH | Gestor |
| `/api/v1/chamado/{id}/alterarStatus` | PATCH | Gestor |
| `/api/v1/chamado/{id}/deletarChamado` | DELETE| Gestor, Administrador|

## Endpoints UsuarioController
| Endpoint | Método | Quem pode acessar |
|---|---|---|
| `/api/v1/usuario/atribuir-perfil` | POST | Administrador |
| `/api/v1/usuario/{usuarioId}/empresa` | PATCH | Administrador |

## Endpoints AuthController
| Endpoint | Método | Quem pode acessar |
|---|---|---|
| `/api/v1/auth/registro` | POST | Público(sem login) |
| `/api/v1/auth/login` | POST | Público(sem login)|

## Endpoints EmpresaController
| Endpoint | Método | Quem pode acessar |
|---|---|---|
| `/api/v1/empresa/cadastraEmpresa` | POST | Administrador |

## Endpoints EmpresaController
| Endpoint | Método | Quem pode acessar |
|---|---|---|
| `api/v1/IAController/PostIA` | POST | Administrador |

### Regras de negócio
- Um chamado aberto não pode ser excluído.
- Apenas usuários vinculados a uma empresa podem abrir chamados.
- Não é possível atribuir um usuário não técnico a um chamado.
- Cliente abre chamados para a sua empresa
- Técnicos só podem comentar nos chamados em que são responsáveis; Gestores podem comentar em qualquer chamado.
- Não é possível alterar um chamado fechado.
- Apenas usuários clientes podem ser atribuídos a uma empresa.
- Não é possível atribuir clientes a empresas inativas.

## Como Rodar

### Pré Requisitos
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (para rodar as migrations)
- Ferramenta do Entity Framework: `dotnet tool install --global dotnet-ef`

### Passo a passo

1. Clone o repositório:
   ```bash
   git clone https://github.com/GiovaneStopaCordeiroDev/FlowDeskApi.git
   cd FlowDeskApi
   ```

2. Crie o arquivo `.env` a partir do modelo e preencha os valores:
   ```bash
   cp .env.example .env
   ```
   - `POSTGRES_PASSWORD`: senha do banco (escolha qualquer uma)
   - `JWT_SECRET`: chave para assinar os tokens (mínimo de 32 caracteres)

3. Suba o banco de dados:
   ```bash
   docker compose up -d db
   ```

4. Crie as tabelas (rodando as migrations):
   ```bash
   cd "FlowDesk(API)"
   dotnet ef database update --connection "Host=localhost;Port=5433;Database=FlowDeskDb;Username=postgres;Password=SUA_SENHA"
   cd ..
   ```

5. Suba a API:
   ```bash
   docker compose up -d
   ```

6. Acesse o Swagger: http://localhost:8080/swagger

## Testes

Para rodar os testes:
```
dotnet test
```

## Alterações futuras
- Cliente pode listar seus próprios chamados somente

## Autor

**Giovane Stopa Cordeiro**
- LinkedIn: [Giovane Stopa Cordeiro](https://www.linkedin.com/in/giovane-stopa-cordeiro/)
