using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using projeto_grafos_cs.Services;
using System.Collections.Generic;

namespace projeto_grafos_cs.Pages
{
    /// <summary>
    /// PageModel (Code-Behind) responsável por processar os formulários da página Index.cshtml.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly NetworkGraphService _graphService;

        public IndexModel(NetworkGraphService graphService)
        {
            _graphService = graphService;
        }

        public Dictionary<string, List<string>> AdjacencyList { get; private set; } = new();
        public List<string>? ShortestPathResult { get; private set; }

        [TempData]
        public string? StatusMessage { get; set; }

        [TempData]
        public bool IsError { get; set; }

        [BindProperty]
        public string? NewVertex { get; set; }

        [BindProperty]
        public string? EdgeFrom { get; set; }

        [BindProperty]
        public string? EdgeTo { get; set; }

        [BindProperty]
        public string? PathFrom { get; set; }

        [BindProperty]
        public string? PathTo { get; set; }

        [BindProperty]
        public string? VertexToRemove { get; set; }

        public void OnGet()
        {
            AdjacencyList = _graphService.GetFullGraph();
        }

        public IActionResult OnPostAddVertex()
        {
            if (string.IsNullOrWhiteSpace(NewVertex))
            {
                StatusMessage = "Informe o nome do usuário (vértice).";
                IsError = true;
                return RedirectToPage();
            }

            bool created = _graphService.AddUser(NewVertex);
            if (!created)
            {
                StatusMessage = $"O usuário '{NewVertex}' já existe no grafo.";
                IsError = true;
            }
            else
            {
                StatusMessage = $"Usuário '{NewVertex}' adicionado com sucesso!";
                IsError = false;
            }

            return RedirectToPage();
        }

        public IActionResult OnPostAddEdge()
        {
            if (string.IsNullOrWhiteSpace(EdgeFrom) || string.IsNullOrWhiteSpace(EdgeTo))
            {
                StatusMessage = "Selecione os dois usuários para conectar.";
                IsError = true;
                return RedirectToPage();
            }

            if (EdgeFrom == EdgeTo)
            {
                StatusMessage = "Não é permitido conectar um usuário a ele mesmo.";
                IsError = true;
                return RedirectToPage();
            }

            _graphService.ConnectUsers(EdgeFrom, EdgeTo);
            StatusMessage = $"Conexão criada entre '{EdgeFrom}' e '{EdgeTo}'!";
            IsError = false;

            return RedirectToPage();
        }

        public IActionResult OnPostShortestPath()
        {
            AdjacencyList = _graphService.GetFullGraph();

            if (string.IsNullOrWhiteSpace(PathFrom) || string.IsNullOrWhiteSpace(PathTo))
            {
                StatusMessage = "Selecione origem e destino para calcular o caminho.";
                IsError = true;
                return Page();
            }

            var path = _graphService.GetShortestPath(PathFrom, PathTo);
            if (path == null)
            {
                StatusMessage = $"Não existe caminho conectado entre '{PathFrom}' e '{PathTo}'.";
                IsError = true;
            }
            else
            {
                ShortestPathResult = path;
                StatusMessage = $"Menor caminho encontrado ({path.Count - 1} graus de separação)!";
                IsError = false;
            }

            return Page();
        }

        public IActionResult OnPostRemoveVertex()
        {
            if (string.IsNullOrWhiteSpace(VertexToRemove))
            {
                StatusMessage = "Selecione um usuário para remover.";
                IsError = true;
                return RedirectToPage();
            }

            bool removed = _graphService.RemoveUser(VertexToRemove);
            StatusMessage = removed
                ? $"Usuário '{VertexToRemove}' e suas conexões foram removidos."
                : $"Usuário '{VertexToRemove}' não encontrado.";
            IsError = !removed;

            return RedirectToPage();
        }
    }
}