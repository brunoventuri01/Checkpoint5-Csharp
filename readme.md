# ImoveisApi – Gestão de Imóveis e Leads (EF Core + SQLite)

API em .NET 8 que gerencia **Imóveis** e **Leads** com relacionamento 1:N, usando **Entity Framework Core** (SQLite) e documentação no **Swagger**.

## 🎯 Tema

Gestão imobiliária: cadastrar imóveis e registrar leads interessados em cada imóvel.

## ✅ Requisitos atendidos

* Linguagem **C#**
* **CRUD completo** para Imóveis e Leads
* **Entity Framework Core** com **SQLite**
* **Relacionamento 1:N** (Imóvel → Leads)
* **Migrations** (criação/atualização do banco)
* **Swagger** para testar os endpoints

## 🧰 Stack

* .NET 8 Web API
* EF Core 9 + SQLite
* Swashbuckle (Swagger)

## 🚀 Como rodar

Pré-requisitos:

* .NET 8 SDK instalado

Passos:

```bash
cd ImoveisApi
dotnet restore
dotnet ef database update
dotnet run
```

Acesse:

* Swagger: `http://localhost:<porta>/swagger`

> A porta aparece no console após `dotnet run` (ex.: `http://localhost:5086`).

## ⚙️ Configuração

`appsettings.json` já aponta para `Data Source=imoveis.db`.

## 📚 Endpoints principais

### Imóveis

* `GET    /api/Imoveis` – lista todos
* `GET    /api/Imoveis/{id}` – busca por id
* `POST   /api/Imoveis` – cria
* `PUT    /api/Imoveis/{id}` – atualiza
* `DELETE /api/Imoveis/{id}` – remove (apaga Leads em cascata)

**Exemplo – POST /api/Imoveis**

```json
{
  "titulo": "Sobrado 3 dormitórios – Vila Paulistana",
  "endereco": "R. Jaupaci, 525 - São Paulo/SP",
  "preco": 535000,
  "quartos": 3,
  "banheiros": 4,
  "vagas": 3,
  "areaPrivativaM2": 128
}
```

### Leads

* `GET    /api/Leads` – lista todos
* `GET    /api/Leads/{id}` – busca por id
* `POST   /api/Leads` – cria (valida `ImovelId`)
* `PUT    /api/Leads/{id}` – atualiza
* `DELETE /api/Leads/{id}` – remove

**Exemplo – POST /api/Leads**

```json
{
  "nome": "Kevin",
  "email": "kevin@exemplo.com",
  "telefone": "1199999-0000",
  "imovelId": 1
}
```

## 🏗️ Estrutura

```
ImoveisApi/
  Controllers/
    ImoveisController.cs
    LeadsController.cs
  Data/
    AppDbContext.cs
  Models/
    Imovel.cs
    Lead.cs
  Migrations/
  appsettings.json
  Program.cs
```

## 🔒 Observações técnicas

* Serialização configurada com `ReferenceHandler.IgnoreCycles` para evitar ciclo JSON (Lead ↔ Imóvel).
* Delete em **cascata**: ao excluir um Imóvel, os Leads vinculados são removidos.

## 👥 Integrantes
* Bruno Venturi Lopes Vieira – RM 99431
* Ricardo Matos – RM 95906
* João Gabriel Dias – RM 99092
* Guilherme Alves de Lima – RM 550433
* Leonardo de Oliveira Ruiz – RM 98901

