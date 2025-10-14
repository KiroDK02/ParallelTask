using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Diagnostics.Runtime;
using ParallelTask.ParallelUnionFind;
using ParallelTask.SequentialUnionFind;
using Perfolizer.Mathematics.Randomization;

namespace ParallelTask
{
    public class Graph
    {
        public Graph(IList<int>[] adjList, IUnionFind.UnionFindEnum typeStrategy)
        {
            Edges = [];
            CountVertices = adjList.Length;

            for (int vertex = 0; vertex < adjList.Length; vertex++)
                foreach (int adjVertex in adjList[vertex])
                    Edges.Add((vertex, adjVertex));
            new Shuffler(128).Shuffle(Edges);

            _unionFindStrategy = typeStrategy switch
            {
                IUnionFind.UnionFindEnum.SequentialBase => new SequentialUnionFindBase(CountVertices),
                IUnionFind.UnionFindEnum.SequentialWithPathCompression => new SequentialUnionFindWithPathCompression(CountVertices),
                IUnionFind.UnionFindEnum.ParallelBase => new ParallelUnionFindBase(CountVertices),
                IUnionFind.UnionFindEnum.ParallelWithPartialPathCompression => new ParallelUnionFindWithPartialPathCompression(CountVertices),

                _ => new SequentialUnionFindBase(CountVertices)
            };
        }

        public int CountVertices { get; }
        public List<(int i, int j)> Edges { get; }

        private IUnionFind _unionFindStrategy;

        public int GetCountConnectedComponents() => _unionFindStrategy.GetCountConnectedComponents(Edges);
    }
}
