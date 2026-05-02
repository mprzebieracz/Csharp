namespace Jobs;
 
class Jobs {
    public static async Task RunAllAsync(IJob[] jobs, (int a, int b)[] deps) {
        var n = jobs.Length;
        var graph = new List<int>[n];
        var inDegree = new int[n];
 
        for (int i = 0; i < n; i++) {
            graph[i] = [];
        }
 
        foreach (var (a, b) in deps) {
            graph[a].Add(b);
            inDegree[b]++;
        }
 
        var availible = new Queue<int>();
        for (int i = 0; i < n; i++) {
            if (inDegree[i] == 0) {
                availible.Enqueue(i);
            }
        }
 
        int remaining = n;
        var tasks = new Task[n];
        var tcs = new TaskCompletionSource<bool>();
 
        void ProcessAvailable() {
            while (availible.Count > 0) {
                var i = availible.Dequeue();
                tasks[i] = jobs[i].RunAsync();
                tasks[i].ContinueWith(_ => {
                    foreach (var child in graph[i]) {
                        if (--inDegree[child] == 0) {
                            availible.Enqueue(child);
                        }
                    }
                    if (--remaining > 0) ProcessAvailable();
                    else tcs.SetResult(true);
                }, TaskContinuationOptions.ExecuteSynchronously);
            }
        }
 
        ProcessAvailable();
        await tcs.Task;
    }
}