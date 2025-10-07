using Perfolizer.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelTask.ParallelUnionFind
{
    public abstract class ParallelUnionFind : IUnionFind
    {
        protected int[] _parents;

        public ParallelUnionFind(int countVertices)
        {
            _parents = new int[countVertices];

            for (int i = 0; i < countVertices; i++)
                _parents[i] = i;
        }

        protected abstract int Find(int vertex);
        protected abstract void Union(int vertex1, int vertex2);

        public int GetCountConnectedComponents(IEnumerable<(int i, int j)> graphEdges)
        {
            Parallel.ForEach(graphEdges, edge => Union(edge.i, edge.j));

            int count = 0;

            Parallel.For(0, _parents.Length, vertex =>
            {
                if (_parents[vertex] == vertex)
                    Interlocked.Increment(ref count);
            });

            return count;
        }
    }
}
