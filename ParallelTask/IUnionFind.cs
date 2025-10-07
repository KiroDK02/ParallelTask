using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelTask
{
    public interface IUnionFind
    {
        enum UnionFindEnum
        {
            SequentialBase,
            SequentialWithPathCompression,
            ParallelBase,
            ParallelWithPartialPathCompression,
        }
        int GetCountConnectedComponents(IEnumerable<(int i, int j)> graphEdges);
    }
}
