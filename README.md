# 🌐 Rede Social & Sistema de Conexões com Grafos (C# .NET 8 & Razor Pages)

Projeto full-stack desenvolvido em **C# (.NET 8)** e **ASP.NET Core Razor Pages** para fins de estudo e prática de **Estruturas de Dados (Grafos)**, **Injeção de Dependência**, **Tag Helpers** e **Visualização Interativa de Redes**.

A aplicação simula uma rede social onde os usuários são representados como **vértices (nós)** e suas conexões/amizades como **arestas**, permitindo adicionar/remover pessoas, criar conexões e calcular graus de separação (menor caminho) utilizando o algoritmo **BFS (*Breadth-First Search* / Busca em Largura)**.

---

## 📋 Índice

1. [Arquitetura e Estrutura de Pastas](#-arquitetura-e-estrutura-de-pastas)
2. [Conceitos de Estrutura de Dados Aplicados](#-conceitos-de-estrutura-de-dados-aplicados)
3. [Como Compilar e Executar o Projeto](#-como-compilar-e-executar-o-projeto)
4. [Funcionamento do Razor Pages (Back-end & Front-end)](#-funcionamento-do-razor-pages-back-end--front-end)
5. [Próximos Passos (Ideias de Evolução)](#-próximos-passos-ideias-de-evolução)

---

## 📁 Arquitetura e Estrutura de Pastas

O projeto segue a organização padrão do **ASP.NET Core Razor Pages**, separando a estrutura de dados pura, o gerenciamento de estado em memória e a camada de apresentação:

```text
projeto_grafos_cs/
├── Structures/
│   └── Graph.cs                 # Implementação genérica da estrutura de dados Grafo<T>
├── Services/
│   └── NetworkGraphService.cs   # Serviço Singleton que mantém o grafo em memória (Thread-Safe)
├── Pages/
│   ├── Index.cshtml             # Front-end Razor Pages + SVG interativo e Tailwind CSS
│   └── Index.cshtml.cs          # Code-Behind (PageModel) que processa os formulários HTTP
├── Program.cs                   # Configuração do pipeline ASP.NET Core e Injeção de Dependência
└── projeto_grafos_cs.csproj      # Arquivo de projeto e dependências do .NET 8
```

---

## 🧠 Conceitos de Estrutura de Dados Aplicados

* **Lista de Adjacência (`Dictionary<T, HashSet<T>>`):**
  Cada vértice (`T`) é armazenado como uma chave no dicionário apontando para um conjunto (`HashSet<T>`) de vizinhos. Isso garante tempo médio de inserção e busca em $O(1)$ e impede automaticamente conexões duplicadas.
* **Grafo Não-Direcionado:**
  Ao conectar dois usuários (`Alice` e `Bob`), a aresta é registrada em ambos os sentidos (`Alice -> Bob` e `Bob -> Alice`).
* **Busca em Largura (BFS - `FindShortestPath`):**
  Explora o grafo em camadas utilizando uma fila (`Queue<T>`) e um conjunto de visitados (`HashSet<T>`), garantindo o encontro do trajeto com o menor número de saltos (graus de separação) entre dois usuários.

---

## ⚙️ Como Compilar e Executar o Projeto

### Pré-requisitos

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado na máquina.
* Terminal (PowerShell, Bash, Zsh ou terminal integrado do VS Code / Visual Studio).

### 1. Clonar o repositório e acessar a pasta

```bash
git clone <URL_DO_SEU_REPOSITORIO>
cd projeto_grafos_cs
```

### 2. Restaurar dependências e compilar o código

Para verificar se não há erros de compilação e gerar os binários do projeto:

```bash
dotnet restore
dotnet build
```

### 3. Executar a aplicação

Inicie o servidor web embutido (Kestrel):

```bash
dotnet run
```

*(Opcional — modo watch para recompilar automaticamente ao salvar alterações nos arquivos `.cs` ou `.cshtml`):*

```bash
dotnet watch run
```

### 4. Acessar no navegador

Após executar `dotnet run`, observe no terminal a URL local exibida (exemplo: `http://localhost:5123` ou `https://localhost:7123`) e abra-a no seu navegador.

---

## 🖥️ Funcionamento do Razor Pages (Back-end & Front-end)

Diferente de uma arquitetura SPA separada, no **Razor Pages** o front-end (`Index.cshtml`) e o back-end (`Index.cshtml.cs`) trabalham de forma integrada no servidor:

1. **Persistência em Memória (`Singleton`):**
   O `NetworkGraphService` é registrado via `builder.Services.AddSingleton<NetworkGraphService>()` no `Program.cs`, mantendo os vértices e arestas salvos enquanto a aplicação estiver em execução.
2. **Tag Helpers (`asp-page-handler` e `asp-for`):**
   Cada formulário da interface dispara um método específico no `IndexModel`:
   * `OnPostAddVertex` — Adiciona um novo círculo (usuário) ao grafo.
   * `OnPostAddEdge` — Cria uma linha de conexão (aresta) entre dois usuários.
   * `OnPostShortestPath` — Executa o BFS no servidor e destaca o menor caminho em azul claro no SVG.
   * `OnPostRemoveVertex` — Remove o usuário e limpa todas as suas conexões.
3. **Renderização Visual em SVG:**
   O servidor serializa a lista de adjacência via `@Html.Raw(Json.Serialize(Model.AdjacencyList))` para que o navegador desenhe o grafo em fundo branco com vértices e arestas em azul escuro (`#0A2540`), permitindo arrastar os nós livremente na tela.

---

## 🚀 Próximos Passos (Ideias de Evolução)

* [ ] Adicionar a funcionalidade de **Sugestão de Amigos (2º grau)** na interface `Index.cshtml`.
* [ ] Persistir o estado do grafo em banco de dados utilizando **Entity Framework Core** (SQLite ou PostgreSQL).
* [ ] Implementar **Grafo Ponderado** com pesos nas conexões e cálculo de rota mínima via **Algoritmo de Dijkstra**.
