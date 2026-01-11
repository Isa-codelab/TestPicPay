# 📘 Documentação do Projeto – Teste Técnico Backend (PicPay)

## 1. Visão Geral

Este projeto foi desenvolvido como parte de um **teste técnico backend**, com foco em boas práticas de arquitetura, segurança, autorização e organização de código. O principal objetivo é expor uma API REST funcional, segura e extensível, aplicando conceitos amplamente utilizados em ambientes reais de produção.

A aplicação contempla:

* Autenticação e autorização via **JWT (JSON Web Token)**
* Estruturação correta do **Program.cs**
* Uso de **injeção de dependência**
* Persistência de dados com **Entity Framework Core**
* Separação clara de responsabilidades

---

## 2. Tecnologias Utilizadas

* **.NET (ASP.NET Core Web API)**
* **C#**
* **Docker**
* **Entity Framework Core**
* **JWT (Bearer Token)**
* **Swagger / OpenAPI**
* **Banco de Dados Relacional** (ex: PostgreSQL ou SQL Server)

---

## 3. Arquitetura do Projeto

O projeto segue uma organização baseada em responsabilidades bem definidas, facilitando manutenção, testes e evolução da aplicação.

### Estrutura de Pastas

* **Controllers**
  Responsáveis por receber requisições HTTP, validar entradas básicas e delegar a execução para os serviços.

* **Services**
  Contêm as regras de negócio e a lógica principal da aplicação. Os serviços operam sobre entidades do domínio e retornam resultados para os controllers.

* **Interfaces**
  Definem contratos para os serviços, promovendo baixo acoplamento, maior legibilidade e facilidade para testes e substituição de implementações.

* **Models / Entities**
  Representam as entidades do domínio e o mapeamento para o banco de dados.

* **DTOs (Data Transfer Objects)**
  Responsáveis por transportar dados entre as camadas da aplicação. Os DTOs evitam a exposição direta das entidades do domínio, aumentam a segurança e permitem maior controle sobre os dados de entrada e saída da API.

* **Data / DbContext**
  Contém a configuração do Entity Framework Core, mapeamento das entidades e definição dos relacionamentos via `ModelBuilder`.

Essa separação garante maior clareza entre **camada de apresentação**, **regra de negócio** e **persistência de dados**.

---

## 4. Autenticação e Autorização (JWT)

A segurança da API é baseada em **JWT**:

* O usuário se autentica através de uma rota específica (login)
* Um **token JWT** é gerado e retornado
* O token deve ser enviado no header das requisições protegidas:

```
Authorization: Bearer {token}
```

### Pontos Importantes Aprendidos

* Configuração correta do `Authentication` e `Authorization` no `Program.cs`
* Uso de `Issuer`, `Audience` e `Secret Key`
* Atenção ao **encoding** (UTF8 vs ASCII) ao gerar a chave de segurança
* Ordem correta dos middlewares (`UseAuthentication` antes de `UseAuthorization`)

---

## 5. Configuração do Program.cs

O `Program.cs` é responsável por:

* Registrar serviços no container de DI (`builder.Services.Add...`)
* Configurar autenticação JWT
* Configurar Swagger
* Definir o pipeline de middlewares

### Boas práticas observadas

* Sempre que um pacote é instalado, verificar se ele exige configuração no `builder.Services`
* Manter a configuração organizada e legível
* Separar responsabilidades (auth, swagger, banco, serviços)

---

## 6. Entity Framework Core

O EF Core é utilizado para acesso ao banco de dados:

* Mapeamento das entidades
* Definição de relacionamentos via `ModelBuilder`
* Uso de migrations para versionamento do banco

### Aprendizados Importantes

* Diferença entre regras **estruturais**, **comportamentais** e **de negócio**
* Uso correto de chaves estrangeiras
* Atenção ao comportamento de deleção (`DeleteBehavior`)

---

## 7. Rotas da API

A API expõe rotas REST organizadas por responsabilidade.

Exemplos gerais:

* Rotas públicas (ex: autenticação)
* Rotas protegidas por `[Authorize]`

O Swagger facilita a visualização, teste e validação das rotas.

---

## 8. Swagger

O Swagger foi configurado para:

* Documentar automaticamente os endpoints
* Permitir testes manuais da API
* Suportar autenticação JWT diretamente pela interface

Isso torna o projeto mais profissional e fácil de validar.

---

## 9. Principais Desafios Enfrentados

Durante o desenvolvimento, alguns pontos exigiram maior atenção:

* Configuração correta do JWT
* Erros relacionados a encoding (UTF8 vs ASCII)
* Entendimento de mensagens de erro pouco claras
* Necessidade de sempre registrar serviços no container de DI

Esses desafios contribuíram significativamente para o aprendizado prático.

---

## 10. Como Rodar o Projeto

### Pré-requisitos

* .NET SDK instalado (versão compatível com o projeto)
* Docker e Docker Compose instalados
* Ferramenta de gerenciamento de banco (opcional)

### Configuração do Ambiente

O projeto utiliza variáveis de ambiente para configuração sensível.

1. Na raiz do projeto, existe um arquivo **`.env.example`** contendo as variáveis necessárias:

   * Connection String do banco de dados
   * Chave e configurações do JWT

2. Crie um arquivo **`.env`** com base no `.env.example` e preencha os valores corretos para o seu ambiente.

> ⚠️ O arquivo `.env` não deve ser versionado.

---

## 11. Banco de Dados com Docker (PostgreSQL)

O projeto conta com um **`docker-compose.yml`** para facilitar a subida do banco de dados PostgreSQL em ambiente local, garantindo padronização e rapidez no setup.

### Subindo o Banco de Dados

1. Na raiz do projeto, execute:

   ```
   docker-compose up -d
   ```

2. O container do PostgreSQL será iniciado utilizando as configurações definidas no `docker-compose.yml` e no arquivo `.env`.

3. Verifique se o banco está ativo:

   ```
   docker ps
   ```

### Observações Importantes

* O container é destinado apenas ao **ambiente de desenvolvimento**
* As credenciais e porta do banco são configuráveis via variáveis de ambiente
* O uso do Docker evita dependência de instalação local do PostgreSQL

---

## 12. Executando a Aplicação

1. Restaurar as dependências:

   ```
   dotnet restore
   ```

2. Aplicar as migrations (se aplicável):

   ```
   dotnet ef database update
   ```

3. Executar o projeto:

   ```
   dotnet run
   ```

4. Acessar o Swagger:

   ```
   https://localhost:{porta}/swagger
   ```

---

## 11. Conclusão

Este projeto consolidou conceitos fundamentais de desenvolvimento backend com .NET, especialmente no que diz respeito a:

* Segurança
* Organização de código
* Arquitetura
* Configuração do pipeline da aplicação

Apesar de denso, o teste proporcionou um ganho técnico relevante e serviu como base sólida para projetos mais complexos no futuro.

---

📌 **Observação:** Este documento reflete o aprendizado adquirido durante o desenvolvimento 
