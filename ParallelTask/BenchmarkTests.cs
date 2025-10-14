using BenchmarkDotNet.Attributes;
using Perfolizer.Mathematics.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelTask
{
    public class BenchmarkTests
    {
        private Graph? graphForSequentialBase;
        private Graph? graphForSequentialWithPathCompression;
        private Graph? graphForParallelBase;
        private Graph? graphForParallelWithPartialPathCompression;

        [Params(50_000, 500_000, 5_000_000)]
        public int N ;
        //private readonly int M = 4_999_999; 

        private List<int>[] adjList = [];

        [GlobalSetup]
        public void Setup()
        {
            var M = N - 1;
            adjList = new List<int>[N];
            for (int i = 0; i < N; i++)
                adjList[i] = [];

            for (int i = 0; i < M; i++)
                adjList[i].Add(i + 1);


            graphForSequentialBase = new(adjList, IUnionFind.UnionFindEnum.SequentialBase);
            graphForSequentialWithPathCompression = new(adjList, IUnionFind.UnionFindEnum.SequentialWithPathCompression);
            graphForParallelBase = new(adjList, IUnionFind.UnionFindEnum.ParallelBase);
            graphForParallelWithPartialPathCompression = new(adjList, IUnionFind.UnionFindEnum.ParallelWithPartialPathCompression);
        }

        [Benchmark(Baseline = true)]
        public int SequentialBase() => graphForSequentialBase!.GetCountConnectedComponents() == 1 ? 1 : throw new Exception($"Bad result");

        [Benchmark]
        public int SequentialWithPathCompression() => graphForSequentialWithPathCompression!.GetCountConnectedComponents() == 1 ? 1 : throw new Exception($"Bad result");

        [Benchmark]
        public int ParallelBase() => graphForParallelBase!.GetCountConnectedComponents() == 1 ? 1 : throw new Exception($"Bad result");

        [Benchmark]
        public int ParallelWithPartialPathCompression() => graphForParallelWithPartialPathCompression!.GetCountConnectedComponents() == 1 ? 1 : throw new Exception($"Bad result");
        //[Benchmark]
        //public int LazyTest() => Lazy.CalcComponents(adjList) == 1 ? 1:throw new Exception($"Bad result") ;
        //[Benchmark]
        //public int LazyParallelTest()
        //{
        //    var res = Lazy.CalcComponentsParallel(adjList);
        //    if (res != 1) throw new Exception($"Bad result {res}");
        //    return res;
        //}
    }
}
