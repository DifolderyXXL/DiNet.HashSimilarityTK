# Top Similarity

## Idea

Highlights files that share a large portion of content so duplicated logic across whole files is easier to spot. It does not guarantee identical logic, mostly surfaces near-exact or 100% matches, and helps find duplicates spread across the codebase.

## Threading & Concurrency

Similarity computation uses `Parallel.ForEach` with default `ParallelOptions` and sharded counters (`ShardedCounter<TKey>`) to reduce lock contention.

## Tests

Benchmarks were run against the [aspnetcore](https://github.com/dotnet/aspnetcore) repository
to measure the impact of `.gitignore`-based filtering on indexing cost and memory usage.

### Environment

| | |
|---|---|
| CPU | Intel Core i5-13420H (8 cores / 12 threads) |
| ShingleSize | 4 |
| NumHashes | 128 (MinHash signature size) |
| ChunkStep | 16 (LSH hyperparameter) |

### Results

| | Default visual studio `.gitignore` | Aligned with repo structure |
|---|---|---|
| Documents processed | 10,837 | 6,120 |
| Lines indexed | 924,105 | 282,968 |
| Average lines per document | 85.27 | 46.24 |
| Unique file extensions | *(mixed)* | `.cs` only |
| Indexing time | ~30 s | ~12 s |
| Peak memory | ~2.5 GB | ~2.1 GB |

**Aligned with repo structure** means the ignore rules were narrowed to the actual
contents of the repository (C# sources only), so generated files, test assets,
docs and vendored dependencies were excluded from indexing.

### Measurement notes

All runs were performed with logging set to
**Debug/Verbose**. Memory consumption was observed in the **Visual Studio diagnostic window** during each run.

### Current Limitations
- **No configurable parallelism level:** `MaxDegreeOfParallelism` is not yet exposed via app config or CLI.
- **Memory vs. bucket cap trade-off:** higher `MaximumBucketSizeAbsolute` or shard counts increase peak RAM usage.
- **IDF-like noise heuristic:** `MaximumBucketSizeAbsolute` acts as a TF-IDF-like cutoff — buckets exceeding this threshold are treated as high-frequency noise.

### Planned
- **Configurable parallelism:** propagate an explicit `MaxDegreeOfParallelism` limit from the application/CLI layer into `JaccardSimilarityOptions` or execution options.
- **CI quality gate:** fail pull requests when similarity exceeds a configured threshold.
- **Scope & version filtering:** add instructions to separate folders, modules, or versions — full-repo scans currently mix V1 and V2 code with high overlap and can flag intentionally identical files (such as templates or generated copies).
