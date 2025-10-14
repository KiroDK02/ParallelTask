using BenchmarkDotNet.Running;
using ParallelTask;
using System;
using System.Collections.Generic;

var summary = BenchmarkRunner.Run<BenchmarkTests>();

var test = new BenchmarkTests() { N = 5 };
test.Setup();
Console.WriteLine(test.SequentialWithPathCompression());

/*List<int>[] adjList = [ [ 1 ], [ 2 ], [ ], [ 4 ], [ ] ];

Graph graph1 = new(adjList, IUnionFind.UnionFindEnum.SequentialBase);
Graph graph2 = new(adjList, IUnionFind.UnionFindEnum.SequentialWithPathCompression);
Graph graph3 = new(adjList, IUnionFind.UnionFindEnum.ParallelBase);
Graph graph4 = new(adjList, IUnionFind.UnionFindEnum.ParallelWithPartialPathCompression);

Console.WriteLine(graph1.GetCountConnectedComponents());
Console.WriteLine(graph2.GetCountConnectedComponents());
Console.WriteLine(graph3.GetCountConnectedComponents());
Console.WriteLine(graph4.GetCountConnectedComponents());
Console.WriteLine(Lazy.CalcComponents(adjList));
*/
static void PrintArray<T>(T[] array)
{
    foreach (T item in array)
        Console.Write($"{item} ");

    Console.WriteLine();
}
