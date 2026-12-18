# Top Similarity

## Idea

Highlights files that share a large portion of content so duplicated logic across whole files is easier to spot. It does not guarantee identical logic, mostly surfaces near-exact or 100% matches, and helps find duplicates spread across a file.

## Threading & Concurrency

Similarity computation uses `Parallel.ForEach` with default `ParallelOptions` and sharded counters (`ShardedCounter<TKey>`) to reduce lock contention.

### Current Limitations
- **No configurable parallelism level:** `MaxDegreeOfParallelism` is not yet exposed via app config or CLI.
- **Memory vs. bucket cap trade-off:** higher `MaximumBucketSizeAbsolute` or shard counts increase peak RAM usage.
- **IDF-like noise heuristic:** `MaximumBucketSizeAbsolute` acts as a TF-IDF-like cutoff — buckets exceeding this threshold are treated as high-frequency noise.

### Planned
- **Configurable parallelism:** propagate an explicit `MaxDegreeOfParallelism` limit from the application/CLI layer into `JaccardSimilarityOptions` or execution options.
- **CI quality gate:** fail pull requests when similarity exceeds a configured threshold.
- **Scope & version filtering:** add instructions to separate folders, modules, or versions — full-repo scans currently mix V1 and V2 code with high overlap and can flag intentionally identical files (such as templates or generated copies).
