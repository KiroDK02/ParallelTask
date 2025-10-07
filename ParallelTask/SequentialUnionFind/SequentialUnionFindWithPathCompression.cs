using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelTask.SequentialUnionFind
{
    public class SequentialUnionFindWithPathCompression : SequentialUnionFind
    {
        private int[] _counts;
        public SequentialUnionFindWithPathCompression(int countVertices)
            : base(countVertices) 
        {
            _counts = new int[countVertices];

            for (int i = 0; i < countVertices; i++) 
                _counts[i] = 1;
        }

        protected override int Find(int vertex)
        {
            int root = vertex;

            while (root != _parents[root])
                root = _parents[root];

            while (vertex != root)
            {
                int parentVertex = _parents[vertex];
                _parents[vertex] = root;
                vertex = parentVertex;
            }

            return root;
        }

        protected override void Union(int vertex1, int vertex2)
        {
            int rootVertex1 = Find(vertex1);
            int rootVertex2 = Find(vertex2);

            if (rootVertex1 == rootVertex2)
                return;

            if (_counts[rootVertex1] < _counts[rootVertex2])
                (rootVertex1, rootVertex2) = (rootVertex2, rootVertex1);

            _parents[rootVertex2] = rootVertex1;
            _counts[rootVertex1] += _counts[rootVertex2];
        }
    }
}
