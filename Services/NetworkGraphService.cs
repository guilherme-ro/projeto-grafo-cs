using projeto_grafos_cs.Structures;
using System.Collections.Generic;

namespace projeto_grafos_cs.Services
{
    /// <summary>
    /// Serviço Singleton que mantém o estado do grafo compartilhado entre todas as requisições HTTP.
    /// </summary>
    public class NetworkGraphService
    {
        private readonly Graph<string> _graph;
        private readonly object _lock = new();

        public NetworkGraphService()
        {
            _graph = new Graph<string>();
            SeedInitialData();
        }

        /// <summary>
        /// Popula o grafo com uma rede inicial para testes.
        /// </summary>
        private void SeedInitialData()
        {
            _graph.AddEdge("Alice", "Bob");
            _graph.AddEdge("Bob", "Carlos");
            _graph.AddEdge("Alice", "Diana");
            _graph.AddEdge("Diana", "Eduardo");
            _graph.AddEdge("Carlos", "Eduardo");
        }

        public bool AddUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            lock (_lock)
            {
                return _graph.AddVertex(name.Trim());
            }
        }

        public bool ConnectUsers(string from, string to)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return false;
            lock (_lock)
            {
                return _graph.AddEdge(from.Trim(), to.Trim());
            }
        }

        public bool RemoveUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            lock (_lock)
            {
                return _graph.RemoveVertex(name.Trim());
            }
        }

        public List<string>? GetShortestPath(string from, string to)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return null;
            lock (_lock)
            {
                return _graph.FindShortestPath(from.Trim(), to.Trim());
            }
        }

        public Dictionary<string, List<string>> GetFullGraph()
        {
            lock (_lock)
            {
                return _graph.GetAdjacencySnapshot();
            }
        }
    }
}