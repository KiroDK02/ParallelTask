using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelTask.ParallelUnionFind
{
    public class ParallelUnionFindBase : ParallelUnionFind
    {
        public ParallelUnionFindBase(int countVertices)
            : base(countVertices) { }

        protected override int Find(int vertex)
        {
            while (vertex != _parents[vertex])
                vertex = _parents[vertex];

            return vertex;
        }

        protected override void Union(int vertex1, int vertex2)
        {
            bool stop = false;

            while (!stop)
            {
                int rootVertex1 = Find(vertex1);
                int rootVertex2 = Find(vertex2);

                if (rootVertex1 == rootVertex2)
                    return;

                if (rootVertex2 == Interlocked.CompareExchange(ref _parents[rootVertex2], rootVertex1, rootVertex2))
                    stop = true;
            }
        }
    }
}
