# 📋 Sistema de Cadastro de Visitantes

Este projeto é uma aplicação simples para controle de entrada e saída de visitantes.

A entrada do visitante é registrada automaticamente no momento do cadastro, enquanto a saída é controlada manualmente por meio de um botão de ação individual para cada visitante.

---

## 🚀 Funcionalidades

* Cadastro de visitantes com os seguintes campos:

  * Posto/Graduação (`PostoGrad`)
  * Nome (`Nome`)
  * OM (`Organização Militar`)
  * IDT (`Identidade`)
  * Visitado (`Visitado`)
* Registro automático da **entrada** (data/hora)
* Registro manual da **saída** através de botão de ação
* Listagem de visitantes ativos
* Atualização do status de saída

---

## 🛠️ Tecnologias Utilizadas

* .NET (ASP.NET Core)
* Entity Framework Core
* Banco de Dados Relacional (SQL Server ou SQLite)

---

## 📦 Estrutura do Projeto

```
/ProjetoVisitantes
│
├── Bin/...
├── Controllers/
│   └── HomeController.cs
│   └── VisitanteController.cs
├── Data/
│   └── DBContext.cs
├── Migrations/
│   └── 20260410092047_Visitantes.cs
|   └── 20260410092047_Visitantes.Designer.cs
|   └── BancoContextModelSnapshot.Designer
├── Models/
│   └── ErrorViewModel.cs
│   └── Visitor.cs
├── obj/...
├── Properties/
│   └── launchSettings.json
├── Repos/
│   └── IVisitanteRepositorio.cs
│   └── VisitanteRepositorio.cs
├── Views/
│   └── Home/
        └── Index.cshtml
│   └── imgs/...
│   └── Shared/...
│   └── Visitante/
        └── Create.cshtml
        └── Delete.cshtml
        └── Edit.cshtml
        └── Index.cshtml
│   └── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/...
├── Program.cs
└── README.md
```

---

## 🧱 Modelo de Dados

Exemplo de entidade `Visitante`:

```csharp
public class Visitante
{
    public int Id { get; set; }
    public string PostoGrad { get; set; }
    public string Nome { get; set; }
    public string Om { get; set; }
    public string Idt { get; set; }
    public string Visitado { get; set; }

    public DateTime Entrada { get; set; } = DateTime.Now;
    public DateTime? Saida { get; set; }
}
```

---

## ⚙️ Inicialização do Projeto

### 1. Restaurar dependências

```bash
dotnet restore
```

---

### 2. Criar e atualizar o banco de dados

Caso ainda não tenha migrations:

```bash
dotnet ef migrations add InitialCreate
```

Aplicar as migrations (build do banco + update):

```bash
dotnet ef database update
```

---

### 3. Executar o projeto

```bash
dotnet run Program.cs
```

---

## ▶️ Fluxo de Uso

1. Usuário cadastra visitante
2. Sistema registra automaticamente a **entrada**
3. Visitante aparece na lista de ativos
4. Ao sair, operador clica no botão **"Registrar Saída"**
5. Sistema grava data/hora de saída

---

## 🧩 Melhorias Futuras

* Autenticação de usuários
* Dashboard com estatísticas
* Exportação de relatórios (PDF/Excel)
* Filtro por data/período
* Integração com leitores de QR Code ou RFID

---

## 📄 Licença

Este projeto é livre para uso e modificação.
