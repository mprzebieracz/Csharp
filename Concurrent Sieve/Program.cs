class Program {
    static bool IsPrime(int p) {
        for (int i = 2; i <= (int)Math.Sqrt(p); i++) {
            if (p % i == 0) return false;
        }
        return true;
    }
 
    static void Main() {
        int t = int.Parse(Console.ReadLine()!);
        int[] queries = new int[t];
        for (int i = 0; i < t; i++) queries[i] = int.Parse(Console.ReadLine()!);
 
        int N = queries.Max();
        int sqrtN = (int)Math.Sqrt(N);
 
        long[] basePrefix = new long[sqrtN + 1];
        List<int> basePrimes = [];
        long currSum = 0;
 
        for (int i = 2; i <= sqrtN; i++) {
            if (IsPrime(i)) {
                basePrimes.Add(i);
                currSum += i;
            }
            basePrefix[i] = currSum;
        }
        long baseSum = currSum;
 
 
        int blockSize = sqrtN;
        int numBlocks = (N - sqrtN + blockSize - 1) / blockSize;
        Dictionary<int, List<int>> blockQueries = [];
        Dictionary<int, List<long>> blockQuerySums = [];
        for (int i = 0; i < numBlocks; i++) {
            blockQueries[i] = [];
            blockQuerySums[i] = [];
        }
 
        List<int> baseQueries = [];
        List<long> baseQuerySums = [];
 
        foreach (var query in queries) {
            if (query <= sqrtN) {
                baseQueries.Add(query);
                baseQuerySums.Add(basePrefix[query]);
            }
            else {
                int block = (query - sqrtN - 1) / blockSize;
                if (!blockQueries.ContainsKey(block)) blockQueries[block] = [];
                blockQueries[block].Add(query);
            }
        }
 
        long[] blockSums = new long[numBlocks];
 
        ThreadLocal<bool[]> isPrime = new(() => new bool[blockSize]);
 
        Parallel.For(0, numBlocks, block => {
            int start = sqrtN + 1 + block * blockSize;
            int end = Math.Min(N, start + blockSize - 1);
            int length = end - start + 1;
            bool[] localIsPrime = isPrime.Value;
            for (int i = 0; i < length; i++) localIsPrime[i] = true;
 
            foreach (var prime in basePrimes) {
                int startIdx = Math.Max(prime * prime, (start + prime - 1) / prime * prime);
                if (startIdx > end) continue;
                for (int i = startIdx; i <= end; i += prime) {
                    localIsPrime[i - start] = false;
                }
            }
 
            long currentSum = 0;
            int currentIdx = 0;
 
            List<int> localQueries = blockQueries[block];
            foreach (var query in localQueries) {
                while (currentIdx < query - start + 1) {
                    if (localIsPrime[currentIdx]) currentSum += currentIdx + start;
                    currentIdx++;
                }
                blockQuerySums[block].Add(currentSum);
            }
            while (currentIdx < length) {
                if (localIsPrime[currentIdx]) currentSum += currentIdx + start;
                currentIdx++;
            }
            blockSums[block] = currentSum;
        });
 
        for (int i = 0; i < baseQueries.Count; i++) {
            Console.WriteLine(baseQuerySums[i]);
        }
 
        long prevBlockSum = baseSum;
        for (int i = 0; i < numBlocks; i++) {
            foreach (var sum in blockQuerySums[i]) {
                Console.WriteLine(prevBlockSum + sum);
            }
            prevBlockSum += blockSums[i];
        }
    }
}