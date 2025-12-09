using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace DMReachability
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int n = 20;                
            double density = 0.3;      
            bool isDirected = true;
            
            Console.WriteLine($"Vertices: {n}");
            Console.WriteLine($"Density: {density}");
            Console.WriteLine($"Directed: {isDirected}\n");

            Graph g = GraphGenerator.GenerateRandomGraph(n, density, isDirected);

            Console.WriteLine("Adjacency List:");
            g.PrintAdjacencyList();

            g.BuildAdjacencyMatrix();
            Console.WriteLine("\nAdjacency Matrix:");
            PrintMatrix(g.AdjMatrix);

            bool[,] dfsList = Reachability.BuildReachabilityDFS_List(g);
            bool[,] bfsList = Reachability.BuildReachabilityBFS_List(g);
            bool[,] dfsMatrix = Reachability.BuildReachabilityDFS_Matrix(g);
            bool[,] bfsMatrix = Reachability.BuildReachabilityBFS_Matrix(g);

            Console.WriteLine("\nReachability (DFS, adjacency list):");
            PrintMatrix(dfsList);

            Console.WriteLine("\nReachability (BFS, adjacency list):");
            PrintMatrix(bfsList);

            Console.WriteLine("\nReachability (DFS, adjacency matrix):");
            PrintMatrix(dfsMatrix);

            Console.WriteLine("\nReachability (BFS, adjacency matrix):");
            PrintMatrix(bfsMatrix);
            
            int graphsCount = 100;
            Console.WriteLine("\nExperimental part\n");
            Experiment.RunTraversalExperiment(n, density, isDirected, graphsCount);
        }

        static void PrintMatrix(bool[,] matrix)
        {
            int n = matrix.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(matrix[i, j] ? "1 " : "0 ");
                Console.WriteLine();
            }
        }

        static void PrintMatrix(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(matrix[i, j] + " ");
                Console.WriteLine();
            }
        }
    }

    public class Graph
    {
        public int VertexCount { get; }
        public bool IsDirected { get; }

        public List<int>[] AdjList { get; }
        public int[,] AdjMatrix { get; private set; }

        public Graph(int n, bool isDirected)
        {
            VertexCount = n;
            IsDirected = isDirected;
            AdjList = new List<int>[n];

            for (int i = 0; i < n; i++)
                AdjList[i] = new List<int>();

            AdjMatrix = new int[n, n];
        }

        public void AddEdge(int u, int v)
        {
            if (u == v) return;
            if (!AdjList[u].Contains(v))
                AdjList[u].Add(v);

            if (!IsDirected)
            {
                if (!AdjList[v].Contains(u))
                    AdjList[v].Add(u);
            }
        }

        public void BuildAdjacencyMatrix()
        {
            int n = VertexCount;
            AdjMatrix = new int[n, n];

            for (int u = 0; u < n; u++)
                foreach (int v in AdjList[u])
                {
                    AdjMatrix[u, v] = 1;
                    if (!IsDirected)
                        AdjMatrix[v, u] = 1;
                }
        }

        public void PrintAdjacencyList()
        {
            for (int u = 0; u < VertexCount; u++)
            {
                Console.Write($"[{u}] → ");
                Console.WriteLine(string.Join(", ", AdjList[u]));
            }
        }
    }

    public static class Reachability
    {
        public static bool[,] BuildReachabilityDFS_List(Graph g)
        {
            int n = g.VertexCount;
            bool[,] result = new bool[n, n];
            bool[] visited = new bool[n];

            for (int s = 0; s < n; s++)
            {
                Array.Clear(visited, 0, n);
                DFS(g, s, visited);

                for (int v = 0; v < n; v++)
                    result[s, v] = visited[v];
            }

            return result;
        }

        private static void DFS(Graph g, int s, bool[] visited)
        {
            Stack<int> st = new Stack<int>();
            st.Push(s);

            while (st.Count > 0)
            {
                int u = st.Pop();
                if (visited[u]) continue;

                visited[u] = true;
                foreach (int v in g.AdjList[u])
                    if (!visited[v])
                        st.Push(v);
            }
        }

        public static bool[,] BuildReachabilityBFS_List(Graph g)
        {
            int n = g.VertexCount;
            bool[,] result = new bool[n, n];
            bool[] visited = new bool[n];

            for (int s = 0; s < n; s++)
            {
                Array.Clear(visited, 0, n);
                BFS(g, s, visited);

                for (int v = 0; v < n; v++)
                    result[s, v] = visited[v];
            }

            return result;
        }

        private static void BFS(Graph g, int s, bool[] visited)
        {
            Queue<int> q = new Queue<int>();
            visited[s] = true;
            q.Enqueue(s);

            while (q.Count > 0)
            {
                int u = q.Dequeue();
                foreach (int v in g.AdjList[u])
                {
                    if (!visited[v])
                    {
                        visited[v] = true;
                        q.Enqueue(v);
                    }
                }
            }
        }

        public static bool[,] BuildReachabilityDFS_Matrix(Graph g)
        {
            int n = g.VertexCount;
            bool[,] result = new bool[n, n];
            bool[] visited = new bool[n];

            for (int s = 0; s < n; s++)
            {
                Array.Clear(visited, 0, n);
                DFS_Matrix(g.AdjMatrix, s, visited);

                for (int v = 0; v < n; v++)
                    result[s, v] = visited[v];
            }

            return result;
        }

        private static void DFS_Matrix(int[,] M, int s, bool[] visited)
        {
            Stack<int> st = new Stack<int>();
            st.Push(s);

            int n = visited.Length;

            while (st.Count > 0)
            {
                int u = st.Pop();
                if (visited[u]) continue;

                visited[u] = true;
                for (int v = 0; v < n; v++)
                    if (M[u, v] == 1 && !visited[v])
                        st.Push(v);
            }
        }
        public static bool[,] BuildReachabilityBFS_Matrix(Graph g)
        {
            int n = g.VertexCount;
            bool[,] result = new bool[n, n];
            bool[] visited = new bool[n];

            for (int s = 0; s < n; s++)
            {
                Array.Clear(visited, 0, n);
                BFS_Matrix(g.AdjMatrix, s, visited);

                for (int v = 0; v < n; v++)
                    result[s, v] = visited[v];
            }

            return result;
        }

        private static void BFS_Matrix(int[,] M, int s, bool[] visited)
        {
            Queue<int> q = new Queue<int>();
            visited[s] = true;
            q.Enqueue(s);

            int n = visited.Length;

            while (q.Count > 0)
            {
                int u = q.Dequeue();
                for (int v = 0; v < n; v++)
                {
                    if (M[u, v] == 1 && !visited[v])
                    {
                        visited[v] = true;
                        q.Enqueue(v);
                    }
                }
            }
        }
    }
    public static class GraphGenerator
    {
        public static Graph GenerateRandomGraph(int n, double density, bool isDirected)
        {
            Graph g = new Graph(n, isDirected);
            Random rnd = new Random();

            long maxEdges = isDirected ? n * (n - 1) : n * (n - 1) / 2;
            long targetEdges = (long)(density * maxEdges);

            var used = new HashSet<(int,int)>();

            while (used.Count < targetEdges)
            {
                int u = rnd.Next(n);
                int v = rnd.Next(n);
                if (u == v) continue;

                int a = u;
                int b = v;

                if (!isDirected && a > b)
                {
                    (a, b) = (b, a);
                }

                if (used.Contains((a, b)))
                    continue;

                used.Add((a, b));
                g.AddEdge(u, v);
            }

            return g;
        }
    }
    public static class Experiment
    {
        public static void RunTraversalExperiment(
            int n,
            double density,
            bool isDirected,
            int graphsCount)
        {
            Console.WriteLine("Traversal Time Experiment (DFS/BFS, List vs Matrix)");
            Console.WriteLine($"Vertices (n): {n}");
            Console.WriteLine($"Density (δ): {density}");
            Console.WriteLine($"Directed:    {isDirected}");
            Console.WriteLine($"Graphs:      {graphsCount}\n");

            double dfsListTotalMs   = 0.0;
            double dfsMatrixTotalMs = 0.0;
            double bfsListTotalMs   = 0.0;
            double bfsMatrixTotalMs = 0.0;

            for (int i = 0; i < graphsCount; i++)
            {
                if (i % 10 == 0)
                    Console.WriteLine($"Processed {i} / {graphsCount} graphs...");

                Graph g = GraphGenerator.GenerateRandomGraph(n, density, isDirected);
                g.BuildAdjacencyMatrix(); 

                var sw = Stopwatch.StartNew();

                sw.Restart();
                Reachability.BuildReachabilityDFS_List(g);
                sw.Stop();
                dfsListTotalMs += sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                Reachability.BuildReachabilityDFS_Matrix(g);
                sw.Stop();
                dfsMatrixTotalMs += sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                Reachability.BuildReachabilityBFS_List(g);
                sw.Stop();
                bfsListTotalMs += sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                Reachability.BuildReachabilityBFS_Matrix(g);
                sw.Stop();
                bfsMatrixTotalMs += sw.Elapsed.TotalMilliseconds;
            }

            double dfsListAvg   = dfsListTotalMs   / graphsCount;
            double dfsMatrixAvg = dfsMatrixTotalMs / graphsCount;
            double bfsListAvg   = bfsListTotalMs   / graphsCount;
            double bfsMatrixAvg = bfsMatrixTotalMs / graphsCount;

            Console.WriteLine("Average time (without graph generation)");
            Console.WriteLine($"DFS Matrix: {dfsMatrixAvg:F6} ms — average time (without graph generation)");
            Console.WriteLine($"DFS Lists:  {dfsListAvg:F6} ms — average time (without graph generation)");
            Console.WriteLine($"BFS Matrix: {bfsMatrixAvg:F6} ms — average time (without graph generation)");
            Console.WriteLine($"BFS Списки:  {bfsListAvg:F6} ms — average time (without graph generation)");
        }
    }
}
