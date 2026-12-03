# EcoCycle

Sistema acadêmico para gestão de resíduos e coleta seletiva. O projeto reúne uma API REST em .NET 8, uma interface web Blazor com arquitetura MVVM e persistência em SQL Server.

## Início rápido

Para executar o sistema, é necessário ter o Docker Desktop instalado e aberto. Não é necessário instalar o .NET SDK nem o SQL Server na máquina: o Docker Compose inicia os serviços, aguarda o banco ficar disponível e a API aplica as migrations automaticamente.

Clone o repositório e entre na pasta do projeto:

```bash
git clone https://github.com/brunayokomizo/EcoCycle.git
cd EcoCycle
```

Inicie os serviços:

```bash
docker compose up --build -d
```

Na primeira execução, o download e a compilação das imagens podem levar alguns minutos. Confira o estado dos serviços:

```bash
docker compose ps
```

Quando o banco estiver `healthy` e os serviços `api` e `web` estiverem em execução, acesse:

| Serviço | Endereço |
|---|---|
| Interface EcoCycle | [http://localhost:8081](http://localhost:8081) |
| API REST | [http://localhost:8080](http://localhost:8080) |
| Documentação Swagger | [http://localhost:8080/swagger](http://localhost:8080/swagger) |
| Verificação da API | [http://localhost:8080/health](http://localhost:8080/health) |

O endpoint `/health` deve responder com estado `Healthy`. No primeiro acesso, use uma das contas locais de demonstração:

| Perfil | Usuário | Senha |
|---|---|---|
| Operador | `operador` | `operador-local` |
| Logística | `logistica` | `logistica-local` |
| Administrador | `admin` | `admin-local` |

Essas credenciais são exclusivas para execução local e fins acadêmicos. Não as utilize em ambientes expostos ou de produção.

## Requisitos

- Docker Desktop atualizado, com Docker Compose v2.
- Portas locais `1433`, `8080` e `8081` disponíveis. Se alguma estiver ocupada, personalize as portas no arquivo `.env`.
- Conexão com a internet na primeira execução para baixar as imagens e dependências.

O SQL Server é executado como imagem `linux/amd64`. No Docker Desktop para Apple Silicon, habilite a emulação x86_64 caso a imagem do banco não iniciar.

## Operação do ambiente

Execute os comandos na pasta raiz do projeto:

```bash
docker compose logs -f
docker compose logs -f api
docker compose stop
docker compose start
docker compose down
```

O primeiro comando acompanha os logs de todos os serviços; os demais mostram os logs da API, param os serviços sem apagar os dados, iniciam serviços parados ou removem os containers e a rede. O volume do banco é mantido por padrão.

Para remover também os dados persistidos e recriar o banco do zero:

```bash
docker compose down -v
docker compose up --build -d
```

O comando `docker compose down -v` apaga permanentemente os dados locais do banco e as chaves de proteção da interface. Use-o somente quando quiser reiniciar o ambiente.

## Executar os testes

Com o .NET SDK 8 instalado, execute:

```bash
dotnet test EcoCycle.sln
```

Os testes xUnit cobrem os controllers da API. Os triggers e as migrations são específicos do SQL Server e devem ser verificados com o banco iniciado pelo Docker Compose.

## API e coleção Postman

Os endpoints de listagem aceitam paginação pelos parâmetros `page` e `pageSize`; o tamanho máximo de página é 100. A API usa JWT e controle de acesso por papel. Para obter um token, envie `POST /api/auth/token` com usuário e senha de demonstração e inclua o token retornado nas demais requisições:

```http
Authorization: Bearer <accessToken>
```

A coleção e o ambiente Postman estão em `deliverables/postman`. Importe os arquivos JSON no Postman e selecione o ambiente EcoCycle. A variável `baseUrl` usa `http://localhost:8080` por padrão.

## Funcionalidades principais

- Cadastro e consulta paginada de pontos de coleta e tipos de resíduos.
- Registro e consulta de descartes, incluindo validação da capacidade do ponto.
- Geração de ordens de coleta ao atingir 80% da capacidade.
- Auditoria automática de descartes de resíduos perigosos.
- Reset do volume acumulado quando uma ordem é concluída.
- Indicadores de resíduos desviados e de carbono evitado.
- Autenticação JWT com papéis de Operador, Logística e Administrador.

## Arquitetura e organização

```text
src/
  EcoCycle.Api/
    Controllers/    Endpoints HTTP, autorização e códigos de resposta
    Data/           Contexto e configuração do Entity Framework Core
    Migrations/     Schema, dados iniciais e triggers do SQL Server
    Models/         Entidades e enums
    Services/       Regras de negócio e emissão de tokens
    ViewModels/     Contratos de entrada, saída e paginação
  EcoCycle.Web/
    Components/     Views Blazor
    Models/         Contratos da interface
    Services/       Cliente HTTP da API
    ViewModels/     Estado e comandos MVVM
tests/
  EcoCycle.Api.Tests/
```

A API aplica a migration inicial ao iniciar e cria os quatro triggers do SQL Server. Os fatores de conversão de carbono incluídos nos dados de demonstração são ilustrativos; substitua-os por valores respaldados por metodologia e fontes ESG antes de usar os indicadores como evidência ambiental.

## Configuração local

O Compose funciona com valores locais padrão. Para personalizar senhas ou portas, copie `.env.example` para `.env` e altere os valores antes de iniciar os serviços. O arquivo `.env` é ignorado pelo Git.

O projeto mantém o alvo `net8.0` para atender ao enunciado acadêmico. O suporte oficial do .NET 8 terminou em novembro de 2026; planeje a atualização para uma versão suportada antes de qualquer uso em produção.
