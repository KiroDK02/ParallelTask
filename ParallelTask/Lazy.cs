using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelTask;

public class MyHashSet<T>
{
    public HashSet<T> set = new();
    public bool Add(T item)
    {
        lock (set)
        {
            return set.Add(item);
        }
    }
    public void UnionWith(MyHashSet<T> other)
    {
        lock (set)
            lock(other.set)
        {
            set.UnionWith(other.set);
        }
    }
    public bool Contains(T item)
    {
        lock (set)
        {
            return set.Contains(item);
        }
    }
    public bool Remove(T item)
    {
        lock (set)
        {
            return set.Remove(item);
        }
    }

    public int Count => set.Count;
}
public class Lazy
{
    public static int CalcComponents(IList<int>[] graph)
    {
        HashSet<HashSet<int>> components = new();
        for (int a = 0; a < graph.Length; a++)
        {
            HashSet<int>? aset = null;
            foreach (var c in components)
                if (c.Contains(a))
                {
                    aset = c;
                    break;
                }
            if (aset == null)
            {
                aset = new HashSet<int>();
                components.Add(aset);
                aset.Add(a);
            }
            foreach (var b in graph[a])
            {
                if (aset.Contains(b))
                    continue;
                HashSet<int>? bset = null;
                foreach (var c in components)
                    if (c.Contains(b))
                    {
                        bset = c;
                        break;
                    }
                if (bset == null)
                    aset.Add(b);
                else
                {

                    aset.UnionWith(bset);
                    components.Remove(bset);
                }
            }
        }
        return components.Count;
    }
    public static int CalcComponentsParallel(IList<int>[] graph)
    {
        MyHashSet<MyHashSet<int>> components = new();
        Parallel.For(0, graph.Length, a =>
        {
            MyHashSet<int>? aset = null;
            lock (components.set)
            {
                foreach (var c in components.set)
                    if (c.Contains(a))
                    {
                        aset = c;
                        break;
                    }
            }
            if (aset == null)
            {
                aset = new();
                components.Add(aset);
                aset.Add(a);
            }
            foreach (var b in graph[a])
            {
                if (aset.Contains(b))
                    continue;
                MyHashSet<int>? bset = null;
                lock (components.set)
                    foreach (var c in components.set)
                        if (c.Contains(b))
                        {
                            bset = c;
                            break;
                        }
                if (bset == null)
                    aset.Add(b);
                else
                {

                    aset.UnionWith(bset);
                    components.Remove(bset);
                }
            }
        });
        return components.Count;
    }
}
