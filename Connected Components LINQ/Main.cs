#if !SATORI
((System.Linq.Expressions.Expression<Action>)(() =>
#endif
    Enumerable.Range(0, int.Parse(Console.ReadLine()!)) // z
        .Select(_ => Console.ReadLine()!.Split(new char[] {' '}, StringSplitOptions.None).Select(int.Parse).ToArray()) // [n, m]
        .Select(a => new {n = a[0], edges = Enumerable.Range(0, a[1]).Select(_ => Console.ReadLine()!.Split(new char[] {' '}, StringSplitOptions.None).Select(int.Parse).ToArray())}) // {n, edges}
        .Select(a => new {sccs = Enumerable.Range(0, a.n).Select(x => new HashSet<int>() {x}).ToList(), edges = a.edges}) // {sccs, edges}
        .Select(a => a.edges.Aggregate(a.sccs,
        (acc, edge) => acc
            .Where(s => !s.Contains(edge[0] - 1) && !s.Contains(edge[1] - 1))
            .Concat(
                new[] {
                    acc.Where(s => s.Contains(edge[0] - 1) || s.Contains(edge[1] - 1))
                    .Aggregate(
                        new HashSet<int>(),
                        (setAcc, setItem) => setAcc.Union(setItem).ToHashSet()
                    )
                    .Union(new[] { edge[0] - 1, edge[1] - 1 })
                    .ToHashSet()
                }
            )
            .ToList()
        ))
        .Select(sccs => new {count = sccs.Count, sizes = sccs.Select(s => s.Count).OrderByDescending(s => s).ToArray()})
        .Select(res => new [] {res.count}.Concat(res.sizes))
        .ToList()
        .ForEach(res => Console.WriteLine(string.Join(" ",res)))
#if !SATORI
)).Compile().Invoke();
#endif