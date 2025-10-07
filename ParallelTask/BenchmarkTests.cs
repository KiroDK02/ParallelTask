using BenchmarkDotNet.Attributes;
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

        private readonly int N = 50_000_000;
        private readonly int M = 49_999_999; 

        private List<int>[] adjList = [];

        [GlobalSetup]
        public void Setup()
        {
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
        public int SequentialBase() => graphForSequentialBase!.GetCountConnectedComponents();

        [Benchmark]
        public int SequentialWithPathCompression() => graphForSequentialWithPathCompression!.GetCountConnectedComponents();

        [Benchmark]
        public int ParallelBase() => graphForParallelBase!.GetCountConnectedComponents();

        [Benchmark]
        public int ParallelWithPartialPathCompression() => graphForParallelWithPartialPathCompression!.GetCountConnectedComponents(); 
    }
}
