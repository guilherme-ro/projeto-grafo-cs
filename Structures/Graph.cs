using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_grafos_cs.Structures
{
    /// <summary>
    /// Implementação de um Grafo Não-Direcionado utilizando Lista de Adjacência.
    /// Usamos Generics (<T>) para permitir vértices de qualquer tipo não-nulo (string, int, etc.).
    /// </summary>
    public class Graph<T> where T : notnull
    {
        // Dictionary armazena cada vértice como chave e um HashSet (sem duplicatas) com seus vizinhos.
        private readonly Dictionary<T, HashSet<T>> _adjacencyList;

        public Graph()
        {
            _adjacencyList = new Dictionary<T, HashSet<T>>();
        }

        /// <summary>
        /// Adiciona um novo vértice (nó/usuário) ao grafo.
        /// </summary>
        public bool AddVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
            {
                _adjacencyList[vertex] = new HashSet<T>();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Cria uma aresta (conexão bidirecional) entre dois vértices.
        /// </summary>
        public bool AddEdge(T vertex1, T vertex2)
        {
            // Evita conectar um vértice a ele mesmo
            if (EqualityComparer<T>.Default.Equals(vertex1, vertex2))
                return false;

            if (!_adjacencyList.ContainsKey(vertex1)) AddVertex(vertex1);
            if (!_adjacencyList.ContainsKey(vertex2)) AddVertex(vertex2);

            _adjacencyList[vertex1].Add(vertex2);
            _adjacencyList[vertex2].Add(vertex1);
            return true;
        }

        /// <summary>
        /// Remove a conexão (aresta) entre dois vértices.
        /// </summary>
        public bool RemoveEdge(T vertex1, T vertex2)
        {
            if (_adjacencyList.ContainsKey(vertex1) && _adjacencyList.ContainsKey(vertex2))
            {
                _adjacencyList[vertex1].Remove(vertex2);
                _adjacencyList[vertex2].Remove(vertex1);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Remove um vértice e limpa todas as arestas conectadas a ele nos outros nós.
        /// </summary>
        public bool RemoveVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
                return false;

            foreach (var neighbor in _adjacencyList[vertex])
            {
                _adjacencyList[neighbor].Remove(vertex);
            }

            _adjacencyList.Remove(vertex);
            return true;
        }

        /// <summary>
        /// Algoritmo BFS (Breadth-First Search / Busca em Largura).
        /// Encontra o menor caminho (menor número de saltos/graus de separação) entre dois vértices.
        /// </summary>
        public List<T>? FindShortestPath(T start, T target)
        {
            if (!_adjacencyList.ContainsKey(start) || !_adjacencyList.ContainsKey(target))
                return null;

            // Fila FIFO para explorar o grafo camada por camada
            var queue = new Queue<T>();
            queue.Enqueue(start);

            // Conjunto de visitados para evitar loops infinitos
            var visited = new HashSet<T> { start };

            // Rastreia o caminho: Chave = Nó Atual, Valor = Nó Anterior
            var predecessors = new Dictionary<T, T?>
            {
                [start] = default
            };

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                // Se chegamos ao destino, reconstruímos o trajeto de trás para frente
                if (EqualityComparer<T>.Default.Equals(current, target))
                {
                    var path = new List<T>();
                    T? step = target;

                    while (step != null && !EqualityComparer<T>.Default.Equals(step, default))
                    {
                        path.Add(step);
                        predecessors.TryGetValue(step, out step);
                    }

                    path.Reverse();
                    return path;
                }

                // Explora todos os vizinhos não visitados do nó atual
                foreach (var neighbor in _adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        predecessors[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Exporta a Lista de Adjacência para exibição e serialização.
        /// </summary>
        public Dictionary<T, List<T>> GetAdjacencySnapshot()
        {
            return _adjacencyList.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.OrderBy(x => x).ToList()
            );
        }
    }
}