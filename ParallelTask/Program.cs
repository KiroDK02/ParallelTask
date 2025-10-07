using BenchmarkDotNet.Running;
using ParallelTask;
using System;
using System.Collections.Generic;

var summary = BenchmarkRunner.Run<BenchmarkTests>();

/*List<int>[] adjList = [ [ 1 ], [ 2 ], [ ], [ 4 ], [ ] ];

Graph graph1 = new(adjList, IUnionFind.UnionFindEnum.SequentialBase);
Graph graph2 = new(adjList, IUnionFind.UnionFindEnum.SequentialWithPathCompression);
Graph graph3 = new(adjList, IUnionFind.UnionFindEnum.ParallelBase);
Graph graph4 = new(adjList, IUnionFind.UnionFindEnum.ParallelWithPartialPathCompression);

Console.WriteLine(graph1.CountConnectedComponents);
Console.WriteLine(graph2.CountConnectedComponents);
Console.WriteLine(graph3.CountConnectedComponents);
Console.WriteLine(graph4.CountConnectedComponents);*/

static void PrintArray<T>(T[] array)
{
    foreach (T item in array)
        Console.Write($"{item} ");

    Console.WriteLine();
}