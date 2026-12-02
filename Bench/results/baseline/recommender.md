```

BenchmarkDotNet v0.15.8, Linux NixOS 26.11 (Zokor)
Intel Core i5-8250U CPU 1.60GHz (Max: 0.40GHz) (Kaby Lake R), 1 CPU, 8 logical and 4 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3


```
| Method    | Songs | Mean        | Error     | StdDev    | Allocated |
|---------- |------ |------------:|----------:|----------:|----------:|
| **Recommend** | **1000**  |    **197.2 μs** |   **3.94 μs** |   **7.87 μs** |     **240 B** |
| **Recommend** | **10000** |  **1,734.2 μs** |  **33.45 μs** |  **46.90 μs** |     **240 B** |
| **Recommend** | **50000** | **11,366.0 μs** | **222.16 μs** | **496.90 μs** |     **240 B** |
