```

BenchmarkDotNet v0.15.8, Linux NixOS 26.11 (Zokor)
Intel Core i5-8250U CPU 1.60GHz (Max: 2.95GHz) (Kaby Lake R), 1 CPU, 8 logical and 4 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3


```
| Method    | Songs | Mean       | Error     | StdDev    | Allocated |
|---------- |------ |-----------:|----------:|----------:|----------:|
| **Recommend** | **1000**  |   **175.5 μs** |   **3.24 μs** |   **3.18 μs** |     **240 B** |
| **Recommend** | **10000** | **1,562.0 μs** |  **29.70 μs** |  **33.01 μs** |     **240 B** |
| **Recommend** | **50000** | **9,925.6 μs** | **194.19 μs** | **199.42 μs** |     **240 B** |
