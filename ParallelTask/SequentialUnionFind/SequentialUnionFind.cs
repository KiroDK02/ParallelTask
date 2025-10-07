using Microsoft.Diagnostics.Tracing.Parsers.Clr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelTask.SequentialUnionFind
{


    public abstract class SequentialUnionFind : IUnionFind
    {
        protected int[] _parents;

        public SequentialUnionFind(int countVertices)
        {
            _parents = new int[countVertices];

            for (int i = 0; i < countVertices; i++)
                _parents[i] = i;
        }

        protected abstract int Find(int vertex);
        protected abstract void Union(int vertex1, int vertex2);

        public int GetCountConnectedComponents(IEnumerable<(int i, int j)> graphEdges)
        {
            foreach ((int edgei, int edgej) in graphEdges)
                Union(edgei, edgej);

            int count = 0;

            for (int vertex = 0; vertex < _parents.Length; vertex++)
                if (_parents[vertex] == vertex)
                    count++;

            return count;
        }
    }
}
