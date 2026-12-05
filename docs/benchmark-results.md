# 整数乗算ベンチマーク結果

このファイルは `AvxUIntMulBenchmarks --report` で生成されます。速度比は同じ CSV 内の計測型・入力・ジョブ・カテゴリに属する基準実装の中央値 ÷ 対象の中央値です。太字は基準実装、ダッシュは値を取得できなかった項目です。

## 概要

38 件の CSV に 661 行の測定結果があります。

| 測定セット | レポート | 行数 | 最大速度比 | 対象 |
| --- | --- | ---: | ---: | --- |
| AdjacentWindowPrototype2Repeat | [AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/AdjacentWindowPrototype2Repeat/results/AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv) | 18 | 1.06× | AdjacentWindowTileBenchmarks Shape=16x16 ReuseAdjacentWindow |
| AdjacentWindowPrototype2 | [AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/AdjacentWindowPrototype2/results/AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv) | 18 | 1.09× | AdjacentWindowTileBenchmarks Shape=32x16 ReuseAdjacentWindow |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.BlockedAvx2Benchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.BlockedAvx2Benchmarks-report.csv) | 35 | 4.97× | BlockedAvx2Benchmarks Shape=31x17 Block64x16 |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.HybridKaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.HybridKaratsubaBenchmarks-report.csv) | 49 | 4.43× | HybridKaratsubaBenchmarks Shape=256x256 BlockedKaratsuba128 |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv) | 70 | 5.60× | KaratsubaBenchmarks Lengths=4096x4096 Karatsuba64 |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_N65_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_N65_-report.csv) | 12 | 2.67× | MultiplicationBenchmarks&lt;N65&gt; Profile=Dense ScalarKernel |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N1024_-report.csv) | 12 | 2.29× | MultiplicationBenchmarks&lt;Pow2.N1024&gt; Profile=Unbalanced ScalarKernel |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N16_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N16_-report.csv) | 12 | 3.26× | MultiplicationBenchmarks&lt;Pow2.N16&gt; Profile=Dense ScalarKernel |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv) | 12 | 2.00× | MultiplicationBenchmarks&lt;Pow2.N256&gt; Profile=Dense ScalarKernel |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N64_-report.csv) | 12 | 2.08× | MultiplicationBenchmarks&lt;Pow2.N64&gt; Profile=Dense ScalarKernel |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv) | 12 | 9.90× | TrialApiBenchmarks&lt;ApiN1024&gt; Profile=Dense TrialFixedWidth |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv) | 12 | 6.57× | TrialApiBenchmarks&lt;ApiN256&gt; Profile=Dense TrialFixedWidth |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv) | 12 | 3.60× | TrialApiBenchmarks&lt;ApiN64&gt; Profile=Dense TrialFixedWidth |
| BenchmarkDotNet.Artifacts | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv) | 12 | 0.98× | TrialApiBenchmarks&lt;ApiN8&gt; Profile=Dense TrialFixedWidth |
| BenchmarkDotNet.Artifacts | [BenchmarkRun-joined-2026-12-03-22-41-56-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/BenchmarkRun-joined-2026-12-03-22-41-56-report.csv) | 60 | 4.13× | MultiplicationBenchmarks&lt;N16&gt; Profile=Dense ScalarKernel |
| R2AnalysisRepeat | [AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/R2AnalysisRepeat/results/AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv) | 9 | — | — |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv) | 12 | 13.34× | TrialApiBenchmarks&lt;ApiN1024&gt; Profile=Dense R2FixedWidth |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv) | 12 | 9.38× | TrialApiBenchmarks&lt;ApiN256&gt; Profile=Dense R2FixedWidth |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN257_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN257_-report.csv) | 6 | 8.97× | TrialApiBenchmarks&lt;ApiN257&gt; Profile=Dense R2Expanded |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv) | 6 | 8.96× | TrialApiBenchmarks&lt;ApiN64&gt; Profile=Dense R2Expanded |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN65_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN65_-report.csv) | 6 | 5.97× | TrialApiBenchmarks&lt;ApiN65&gt; Profile=Dense R2Expanded |
| Radix2Api | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv) | 6 | 3.94× | TrialApiBenchmarks&lt;ApiN8&gt; Profile=Dense R2FixedWidth |
| Radix2Recursion | [AvxUIntMulBenchmarks.Radix2RecursionBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Recursion/results/AvxUIntMulBenchmarks.Radix2RecursionBenchmarks-report.csv) | 32 | 1.59× | Radix2RecursionBenchmarks Shape=64x64 Threshold256 |
| Radix2TilesInitial | [AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2TilesInitial/results/AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv) | 26 | 1.77× | Radix2TileBenchmarks Shape=129x129 Radix2 |
| RemainderSplitPrototype1Repeat | [AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitPrototype1Repeat/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv) | 14 | 1.42× | RemainderSplitBenchmarks Shape=31x31 MergedColumns |
| RemainderSplitPrototype1 | [AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitPrototype1/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv) | 24 | 1.31× | RemainderSplitBenchmarks Shape=31x31 MergedColumns |
| RemainderSplitR2 | [AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitR2/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv) | 12 | 1.38× | RemainderSplitBenchmarks Shape=31x31 MergedColumns |
| Stage1BaselineRepeat | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage1BaselineRepeat/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv) | 9 | 1.44× | MultiplicationBenchmarks&lt;Pow2.N256&gt; Profile=Unbalanced FixedWidthMul |
| Stage1Repeat | [AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage1Repeat/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv) | 9 | 1.05× | MultiplicationBenchmarks&lt;Pow2.N256&gt; Profile=Unbalanced ExpandedMul |
| Stage2Repeat | [AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage2Repeat/results/AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv) | 12 | 5.40× | KaratsubaBenchmarks Lengths=4096x4096 Karatsuba64 |
| Stage3ApiFinal | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv) | 12 | 10.44× | TrialApiBenchmarks&lt;ApiN1024&gt; Profile=Dense TrialExpanded |
| Stage3ApiFinal | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv) | 12 | 5.98× | TrialApiBenchmarks&lt;ApiN256&gt; Profile=Dense TrialExpanded |
| Stage3ApiFinal | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv) | 12 | 6.12× | TrialApiBenchmarks&lt;ApiN64&gt; Profile=Dense TrialExpanded |
| Stage3ApiFinal | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv) | 12 | 1.06× | TrialApiBenchmarks&lt;ApiN8&gt; Profile=Unbalanced TrialExpanded |
| Stage3ApiRepeat | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiRepeat/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv) | 4 | 12.02× | TrialApiBenchmarks&lt;ApiN1024&gt; Profile=Dense TrialFixedWidth |
| Stage3ApiRepeat | [AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiRepeat/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv) | 12 | 1.03× | TrialApiBenchmarks&lt;ApiN8&gt; Profile=Unbalanced TrialExpanded |
| UnbalancedBlockPrototype3Repeat | [AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/UnbalancedBlockPrototype3Repeat/results/AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv) | 22 | 1.30× | UnbalancedBlockBenchmarks Shape=768x255 ShortOperand |
| UnbalancedBlockPrototype3 | [AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/UnbalancedBlockPrototype3/results/AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv) | 22 | 1.31× | UnbalancedBlockBenchmarks Shape=511x255 ShortOperand |

## AdjacentWindowPrototype2Repeat

### AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv

[AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/AdjacentWindowPrototype2Repeat/results/AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| AdjacentWindowTileBenchmarks | Shape=128x16 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 520.44 | 513.96 | 21.034 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=128x16 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 489.63 | 484.6 | 10.46 | 0 B | 1.06× |
| AdjacentWindowTileBenchmarks | Shape=128x8 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 324.42 | 323.48 | 2.164 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=128x8 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 314.52 | 314.3 | 1.732 | 0 B | 1.03× |
| AdjacentWindowTileBenchmarks | Shape=16x16 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 104.33 | 103.96 | 1.02 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=16x16 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 98.03 | 97.74 | 2.101 | 0 B | 1.06× |
| AdjacentWindowTileBenchmarks | Shape=16x8 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 63.97 | 63.38 | 1.183 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=16x8 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 64.38 | 64.44 | 0.567 | 0 B | 0.98× |
| AdjacentWindowTileBenchmarks | Shape=32x16 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 163.59 | 162.86 | 4.72 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=32x16 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 158.07 | 155.74 | 5.426 | 0 B | 1.05× |
| AdjacentWindowTileBenchmarks | Shape=32x8 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 101.09 | 101.05 | 1.43 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=32x8 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 101.04 | 100.57 | 1.508 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=64x16 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 302.98 | 283.97 | 34.119 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=64x16 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 271.53 | 269.94 | 5.478 | 0 B | 1.05× |
| AdjacentWindowTileBenchmarks | Shape=64x8 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 174.42 | 174.32 | 1.356 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=64x8 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 169.42 | 169.51 | 0.814 | 0 B | 1.03× |
| AdjacentWindowTileBenchmarks | Shape=8x8 | Job-GLVMLQ .NET 8.0 X64 | — | **Current** | 46.65 | 46.68 | 0.239 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=8x8 | Job-GLVMLQ .NET 8.0 X64 | — | ReuseAdjacentWindow | 45.84 | 45.68 | 0.445 | 0 B | 1.02× |

## AdjacentWindowPrototype2

### AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv

[AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/AdjacentWindowPrototype2/results/AvxUIntMulBenchmarks.AdjacentWindowTileBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| AdjacentWindowTileBenchmarks | Shape=128x16 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 546.2 | 528.12 | 51.986 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=128x16 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 511.62 | 504.77 | 24.654 | 0 B | 1.05× |
| AdjacentWindowTileBenchmarks | Shape=128x8 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 374.89 | 336.81 | 69.654 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=128x8 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 317.78 | 317.31 | 3.389 | 0 B | 1.06× |
| AdjacentWindowTileBenchmarks | Shape=16x16 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 108.51 | 103.92 | 9.158 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=16x16 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 99.06 | 98.83 | 1.089 | 0 B | 1.05× |
| AdjacentWindowTileBenchmarks | Shape=16x8 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 64.83 | 64.93 | 0.377 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=16x8 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 64.46 | 64.62 | 0.561 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=32x16 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 159.3 | 158.32 | 3.668 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=32x16 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 146.52 | 145.11 | 3.905 | 0 B | 1.09× |
| AdjacentWindowTileBenchmarks | Shape=32x8 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 102.18 | 103.06 | 1.936 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=32x8 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 105.62 | 100.06 | 13.052 | 0 B | 1.03× |
| AdjacentWindowTileBenchmarks | Shape=64x16 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 283.83 | 282.09 | 4.281 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=64x16 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 269.83 | 269.97 | 2.593 | 0 B | 1.04× |
| AdjacentWindowTileBenchmarks | Shape=64x8 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 174.71 | 174.83 | 0.772 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=64x8 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 169.47 | 169.83 | 0.837 | 0 B | 1.03× |
| AdjacentWindowTileBenchmarks | Shape=8x8 | Job-RIUFFU .NET 8.0 X64 | — | **Current** | 47.1 | 46.57 | 1.39 | 0 B | 1.00× |
| AdjacentWindowTileBenchmarks | Shape=8x8 | Job-RIUFFU .NET 8.0 X64 | — | ReuseAdjacentWindow | 45.04 | 45.06 | 0.106 | 0 B | 1.03× |

## BenchmarkDotNet.Artifacts

### AvxUIntMulBenchmarks.BlockedAvx2Benchmarks-report.csv

[AvxUIntMulBenchmarks.BlockedAvx2Benchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.BlockedAvx2Benchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| BlockedAvx2Benchmarks | Shape=16x16 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 890.9 | 881.3 | 18.53 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=16x16 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 311.3 | 309.8 | 4.54 | 0 B | 2.84× |
| BlockedAvx2Benchmarks | Shape=16x16 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 243.4 | 243.4 | 0.47 | 0 B | 3.62× |
| BlockedAvx2Benchmarks | Shape=16x16 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 226.7 | 227.1 | 1.23 | 0 B | 3.88× |
| BlockedAvx2Benchmarks | Shape=16x16 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 222.5 | 222.3 | 1.92 | 0 B | 3.96× |
| BlockedAvx2Benchmarks | Shape=256x256 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 107,403.7 | 106,846.1 | 1,055.54 | 1 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=256x256 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 83,003.6 | 83,048.5 | 621.14 | 1 B | 1.29× |
| BlockedAvx2Benchmarks | Shape=256x256 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 40,218.8 | 40,283.6 | 263.31 | 0 B | 2.65× |
| BlockedAvx2Benchmarks | Shape=256x256 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 28,125.3 | 28,133 | 66.83 | 0 B | 3.80× |
| BlockedAvx2Benchmarks | Shape=256x256 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 25,813.6 | 25,825.1 | 342.29 | 0 B | 4.14× |
| BlockedAvx2Benchmarks | Shape=256x256-sparse | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 9,256.2 | 9,131.1 | 300.69 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=256x256-sparse | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 19,799.2 | 19,771.8 | 110.97 | 0 B | 0.46× |
| BlockedAvx2Benchmarks | Shape=256x256-sparse | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 17,187.9 | 17,161.7 | 168.01 | 0 B | 0.53× |
| BlockedAvx2Benchmarks | Shape=256x256-sparse | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 8,863.5 | 8,842.1 | 65.3 | 0 B | 1.03× |
| BlockedAvx2Benchmarks | Shape=256x256-sparse | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 8,142.3 | 8,134.3 | 33.99 | 0 B | 1.12× |
| BlockedAvx2Benchmarks | Shape=256x64 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 25,224.8 | 25,086.6 | 379.47 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=256x64 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 18,781.6 | 18,802.8 | 348.52 | 0 B | 1.33× |
| BlockedAvx2Benchmarks | Shape=256x64 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 11,279.5 | 11,272.7 | 68.06 | 0 B | 2.23× |
| BlockedAvx2Benchmarks | Shape=256x64 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 7,676.2 | 7,670.9 | 29.52 | 0 B | 3.27× |
| BlockedAvx2Benchmarks | Shape=256x64 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 6,889.8 | 6,873.3 | 68.22 | 0 B | 3.65× |
| BlockedAvx2Benchmarks | Shape=31x17 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 2,235 | 2,214.2 | 44 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=31x17 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 737.2 | 733.4 | 9.17 | 0 B | 3.02× |
| BlockedAvx2Benchmarks | Shape=31x17 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 548.6 | 544.6 | 11.87 | 0 B | 4.07× |
| BlockedAvx2Benchmarks | Shape=31x17 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 449.7 | 445.9 | 8.31 | 0 B | 4.97× |
| BlockedAvx2Benchmarks | Shape=31x17 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 466.5 | 466 | 3.13 | 0 B | 4.75× |
| BlockedAvx2Benchmarks | Shape=32x32 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 1,955.3 | 1,953.8 | 9.85 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=32x32 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 1,170.9 | 1,173.4 | 51.45 | 0 B | 1.67× |
| BlockedAvx2Benchmarks | Shape=32x32 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 766.7 | 766.6 | 5.49 | 0 B | 2.55× |
| BlockedAvx2Benchmarks | Shape=32x32 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 583.5 | 581.5 | 4.75 | 0 B | 3.36× |
| BlockedAvx2Benchmarks | Shape=32x32 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 625.7 | 625.1 | 5.7 | 0 B | 3.13× |
| BlockedAvx2Benchmarks | Shape=64x64 | Job-XKOLGG .NET 8.0 X64 | — | **Avx2Schoolbook** | 7,299.5 | 7,246.1 | 135.98 | 0 B | 1.00× |
| BlockedAvx2Benchmarks | Shape=64x64 | Job-XKOLGG .NET 8.0 X64 | — | Block16x4 | 4,560.1 | 4,562.7 | 79.27 | 0 B | 1.59× |
| BlockedAvx2Benchmarks | Shape=64x64 | Job-XKOLGG .NET 8.0 X64 | — | Block32x8 | 2,749.5 | 2,751.6 | 5.13 | 0 B | 2.63× |
| BlockedAvx2Benchmarks | Shape=64x64 | Job-XKOLGG .NET 8.0 X64 | — | Block64x16 | 2,053.8 | 2,045.8 | 38 | 0 B | 3.54× |
| BlockedAvx2Benchmarks | Shape=64x64 | Job-XKOLGG .NET 8.0 X64 | — | Block128x16 | 1,884.7 | 1,873.6 | 28.72 | 0 B | 3.87× |

### AvxUIntMulBenchmarks.HybridKaratsubaBenchmarks-report.csv

[AvxUIntMulBenchmarks.HybridKaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.HybridKaratsubaBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 155,762 | 155,470 | 1,230.1 | 2 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 51,060 | 50,431 | 1,278.2 | 0 B | 3.08× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 56,863 | 56,624 | 605.8 | 1 B | 2.75× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 48,841 | 48,792 | 360.2 | 0 B | 3.19× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 52,658 | 52,680 | 486.3 | 1 B | 2.95× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 55,042 | 55,164 | 447.2 | 1 B | 2.82× |
| HybridKaratsubaBenchmarks | Shape=1024x128 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 51,003 | 50,929 | 299.5 | 0 B | 3.05× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 236,637 | 236,619 | 504.8 | 2 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 100,280 | 99,882 | 1,990.2 | 1 B | 2.37× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 91,922 | 91,720 | 482.5 | 1 B | 2.58× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 78,803 | 78,783 | 247.6 | 1 B | 3.00× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 83,879 | 83,768 | 316.2 | 1 B | 2.82× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 89,098 | 89,084 | 448.7 | 1 B | 2.66× |
| HybridKaratsubaBenchmarks | Shape=1024x256 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 81,974 | 82,044 | 403.2 | 1 B | 2.88× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 21,051 | 21,027 | 57.7 | 0 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 6,389 | 6,400 | 45.1 | 0 B | 3.29× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 7,127 | 7,109 | 68.8 | 0 B | 2.96× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 6,096 | 6,104 | 24.2 | 0 B | 3.44× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 6,707 | 6,736 | 52.7 | 0 B | 3.12× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 6,494 | 6,505 | 31.1 | 0 B | 3.23× |
| HybridKaratsubaBenchmarks | Shape=128x128 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 6,145 | 6,151 | 13.5 | 0 B | 3.42× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 713,041 | 714,076 | 2,847.6 | 7 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 401,286 | 401,015 | 764 | 4 B | 1.78× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 274,466 | 274,648 | 1,539.2 | 3 B | 2.60× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 235,456 | 235,762 | 1,602.3 | 2 B | 3.03× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 254,357 | 254,698 | 2,981.7 | 2 B | 2.80× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 300,065 | 299,884 | 1,340 | 3 B | 2.38× |
| HybridKaratsubaBenchmarks | Shape=2048x512 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 268,572 | 268,834 | 2,110.2 | 3 B | 2.66× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 83,853 | 83,862 | 142.5 | 1 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 24,351 | 24,302 | 121.1 | 0 B | 3.45× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 21,512 | 21,507 | 49.8 | 0 B | 3.90× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 18,954 | 18,913 | 136.9 | 0 B | 4.43× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 20,625 | 20,660 | 106.1 | 0 B | 4.06× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 19,228 | 19,332 | 192.9 | 0 B | 4.34× |
| HybridKaratsubaBenchmarks | Shape=256x256 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 20,242 | 20,261 | 94.9 | 0 B | 4.14× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 4,950,919 | 4,944,387 | 52,706.8 | 49 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 6,480,163 | 6,485,837 | 46,010.5 | 61 B | 0.76× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 1,878,395 | 1,878,339 | 5,743.4 | 15 B | 2.63× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 1,676,681 | 1,676,089 | 5,830.9 | 15 B | 2.95× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 1,890,965 | 1,886,876 | 15,336.2 | 15 B | 2.62× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 1,698,622 | 1,698,333 | 5,103.2 | 15 B | 2.91× |
| HybridKaratsubaBenchmarks | Shape=4096x4096 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 1,670,305 | 1,670,234 | 6,477.9 | 15 B | 2.96× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | **OriginalKaratsuba64** | 6,309 | 6,313 | 19.4 | 0 B | 1.00× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockedOnly | 1,818 | 1,820 | 12.7 | 0 B | 3.47× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba64 | 2,133 | 2,134 | 5.9 | 0 B | 2.96× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba128 | 2,017 | 2,016 | 12.3 | 0 B | 3.13× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockedKaratsuba256 | 1,868 | 1,869 | 11.8 | 0 B | 3.38× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth75Percent | 1,864 | 1,865 | 6.6 | 0 B | 3.38× |
| HybridKaratsubaBenchmarks | Shape=64x64 | Job-FADIRK .NET 8.0 X64 | — | BlockWidth125Percent | 1,859 | 1,862 | 12.2 | 0 B | 3.39× |

### AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv

[AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| KaratsubaBenchmarks | Lengths=1024x1024 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 1,681,611.3 | 1,676,656.2 | 11,541.75 | 15 B | 1.00× |
| KaratsubaBenchmarks | Lengths=1024x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 1,117,038 | 1,109,931.2 | 21,757.05 | 9 B | 1.51× |
| KaratsubaBenchmarks | Lengths=1024x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 757,635.7 | 756,471.9 | 7,180.05 | 7 B | 2.22× |
| KaratsubaBenchmarks | Lengths=1024x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 538,939.6 | 536,870.6 | 4,437.34 | 5 B | 3.12× |
| KaratsubaBenchmarks | Lengths=1024x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 637,602.2 | 635,846.5 | 5,302.73 | 5 B | 2.64× |
| KaratsubaBenchmarks | Lengths=1024x256 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 518,996.4 | 518,580.7 | 1,185.05 | 4 B | 1.00× |
| KaratsubaBenchmarks | Lengths=1024x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 474,704.2 | 471,252.8 | 9,551 | 4 B | 1.10× |
| KaratsubaBenchmarks | Lengths=1024x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 351,737.3 | 351,855.4 | 3,107.7 | 3 B | 1.47× |
| KaratsubaBenchmarks | Lengths=1024x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 237,254.9 | 236,929.5 | 641.74 | 2 B | 2.19× |
| KaratsubaBenchmarks | Lengths=1024x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 280,221.6 | 278,250.5 | 5,825.03 | 2 B | 1.86× |
| KaratsubaBenchmarks | Lengths=128x128 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 27,152.3 | 27,181.2 | 248.57 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=128x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 39,700.9 | 39,613.4 | 221.18 | 0 B | 0.69× |
| KaratsubaBenchmarks | Lengths=128x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 27,904.5 | 27,859.5 | 510.94 | 0 B | 0.98× |
| KaratsubaBenchmarks | Lengths=128x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 18,941.8 | 18,938.8 | 97.41 | 0 B | 1.44× |
| KaratsubaBenchmarks | Lengths=128x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 24,531 | 24,324.5 | 2,101.91 | 0 B | 1.12× |
| KaratsubaBenchmarks | Lengths=16x16 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 812.2 | 809.1 | 12.61 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=16x16 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 1,292.4 | 1,290.7 | 10.06 | 0 B | 0.63× |
| KaratsubaBenchmarks | Lengths=16x16 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 927.1 | 904.4 | 48.83 | 0 B | 0.89× |
| KaratsubaBenchmarks | Lengths=16x16 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 860.5 | 859.5 | 3.61 | 0 B | 0.94× |
| KaratsubaBenchmarks | Lengths=16x16 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 854.3 | 850.9 | 14.44 | 0 B | 0.95× |
| KaratsubaBenchmarks | Lengths=256x128 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 77,450.8 | 77,661.2 | 484.14 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 79,588.1 | 79,418.3 | 1,237.23 | 1 B | 0.98× |
| KaratsubaBenchmarks | Lengths=256x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 56,593.1 | 56,496.9 | 197.87 | 0 B | 1.37× |
| KaratsubaBenchmarks | Lengths=256x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 38,762.7 | 38,118.4 | 886.82 | 0 B | 2.04× |
| KaratsubaBenchmarks | Lengths=256x128 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 44,119.1 | 43,850.2 | 510.2 | 0 B | 1.77× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 52,226.8 | 51,987.6 | 435.64 | 1 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 85,777.9 | 85,592 | 829.34 | 1 B | 0.61× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 56,917 | 56,951.4 | 301.8 | 1 B | 0.91× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 42,551.4 | 40,350.2 | 4,809.87 | 0 B | 1.29× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 44,172 | 44,061.3 | 461.48 | 0 B | 1.18× |
| KaratsubaBenchmarks | Lengths=256x192 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 80,438.5 | 77,734.3 | 4,838.02 | 1 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x192 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 106,562.1 | 105,916.1 | 1,650.3 | 1 B | 0.73× |
| KaratsubaBenchmarks | Lengths=256x192 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 73,321.7 | 73,195.9 | 538.56 | 1 B | 1.06× |
| KaratsubaBenchmarks | Lengths=256x192 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 51,155.4 | 51,205.9 | 217.96 | 0 B | 1.52× |
| KaratsubaBenchmarks | Lengths=256x192 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 61,361.4 | 61,357.5 | 226.3 | 1 B | 1.27× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 129,249 | 128,890.2 | 1,013.75 | 1 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 120,478.8 | 120,200.3 | 2,072.58 | 1 B | 1.07× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 89,663.4 | 89,576 | 387.74 | 1 B | 1.44× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 58,992.7 | 58,663.7 | 559.96 | 1 B | 2.20× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 66,501.5 | 66,212.3 | 1,415.09 | 1 B | 1.95× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 25,644.1 | 25,554.9 | 298.87 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 55,009.5 | 54,895.7 | 506.67 | 0 B | 0.47× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 35,764.3 | 35,761.1 | 58.91 | 0 B | 0.71× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 26,003.3 | 26,043.1 | 98.4 | 0 B | 0.98× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 27,421.9 | 27,399.1 | 317.57 | 0 B | 0.93× |
| KaratsubaBenchmarks | Lengths=32x32 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 1,838.1 | 1,836.4 | 17.39 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=32x32 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 4,211.3 | 4,211.5 | 45.3 | 0 B | 0.44× |
| KaratsubaBenchmarks | Lengths=32x32 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 3,048.4 | 3,048.8 | 12.72 | 0 B | 0.60× |
| KaratsubaBenchmarks | Lengths=32x32 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 1,841.9 | 1,837.4 | 37.64 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=32x32 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 1,853.3 | 1,841.4 | 36.28 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 7,530,579.2 | 7,487,663.6 | 154,868.5 | 67 B | 1.00× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 4,298,303.1 | 4,298,053.1 | 24,189.36 | 23 B | 1.74× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 3,296,216.1 | 3,312,309.4 | 45,585.71 | 23 B | 2.26× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 2,107,332.7 | 2,108,268.8 | 5,833.22 | 15 B | 3.55× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 2,627,361.2 | 2,563,481.2 | 180,224.31 | 23 B | 2.92× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 28,216,121.4 | 28,006,650 | 491,400.1 | 184 B | 1.00× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 10,108,555.6 | 10,025,388.9 | 140,812.52 | 82 B | 2.79× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 6,912,440.3 | 6,920,827.3 | 45,131.44 | 67 B | 4.05× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 5,137,567.9 | 5,003,912.5 | 342,619.76 | 46 B | 5.60× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 5,723,065.9 | 5,737,176.9 | 161,653.53 | 57 B | 4.88× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 9,195.9 | 9,119.4 | 328.03 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 12,878.3 | 12,876.7 | 158.21 | 0 B | 0.71× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 8,920.4 | 8,914.3 | 89.05 | 0 B | 1.02× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 6,426 | 6,353.8 | 135.08 | 0 B | 1.44× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 8,033.8 | 7,956 | 178.06 | 0 B | 1.15× |
| KaratsubaBenchmarks | Lengths=65x65 | Job-PRZLKE .NET 8.0 X64 | — | **Avx2Schoolbook** | 12,496.8 | 12,448.3 | 123.45 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=65x65 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba16 | 15,687.4 | 15,485.3 | 504.77 | 0 B | 0.80× |
| KaratsubaBenchmarks | Lengths=65x65 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba32 | 12,092.2 | 11,997.2 | 191.47 | 0 B | 1.04× |
| KaratsubaBenchmarks | Lengths=65x65 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba64 | 9,011.3 | 8,995.8 | 141.74 | 0 B | 1.38× |
| KaratsubaBenchmarks | Lengths=65x65 | Job-PRZLKE .NET 8.0 X64 | — | Karatsuba128 | 9,836.5 | 9,826.9 | 31.64 | 0 B | 1.27× |

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_N65_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_N65_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_N65_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 8,957.3 | 8,912.2 | 96.8 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 3,337.7 | 3,331.9 | 29.28 | 0 B | 2.67× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 12,580.2 | 12,471.5 | 220.18 | 568 B | 0.71× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 10,711 | 10,579.3 | 428.9 | 568 B | 0.84× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 2,238.1 | 2,227.2 | 45.68 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 951.1 | 949.1 | 5.21 | 0 B | 2.35× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 2,611.5 | 2,584.6 | 67.98 | 568 B | 0.86× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 2,277.4 | 2,267.8 | 27.92 | 568 B | 0.98× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 1,438.6 | 1,437 | 16.96 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 3,404.8 | 3,392.9 | 31.79 | 0 B | 0.42× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 1,563.1 | 1,559.6 | 26.7 | 568 B | 0.92× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 1,553.3 | 1,532.2 | 69.57 | 568 B | 0.94× |

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N1024_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N1024_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 1,652,400 | 1,646,300 | 35,060 | 15 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 802,500 | 797,200 | 9,490 | 6 B | 2.07× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 1,640,000 | 1,641,100 | 4,040 | 8255 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 1,651,300 | 1,646,200 | 14,430 | 8252 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 471,300 | 470,700 | 3,730 | 3 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 205,500 | 205,300 | 730 | 1 B | 2.29× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 436,400 | 435,900 | 2,270 | 8243 B | 1.08× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 968,900 | 966,100 | 9,280 | 8243 B | 0.49× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 111,800 | 111,300 | 1,540 | 1 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 798,500 | 795,400 | 7,140 | 6 B | 0.14× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 112,100 | 111,800 | 920 | 8241 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N1024&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 112,700 | 112,600 | 1,330 | 8241 B | 0.99× |

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N16_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N16_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N16_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 790.93 | 794.43 | 8.736 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 246.23 | 243.54 | 8.256 | 0 B | 3.26× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 821.03 | 817.7 | 9.747 | 176 B | 0.97× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 856.32 | 859.51 | 31.046 | 176 B | 0.92× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 210 | 209.99 | 3.292 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 95.86 | 95.18 | 2.214 | 0 B | 2.21× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 215.23 | 217.12 | 3.599 | 176 B | 0.97× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 227.68 | 225.93 | 6.723 | 176 B | 0.93× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 281.91 | 281.25 | 2.047 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 248.27 | 248.32 | 1.447 | 0 B | 1.13× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 349 | 346.13 | 5.708 | 176 B | 0.81× |
| MultiplicationBenchmarks&lt;Pow2.N16&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 300.75 | 299.59 | 2.157 | 176 B | 0.94× |

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 104,179 | 104,017 | 854.3 | 1 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 52,104 | 52,051 | 100.5 | 0 B | 2.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 104,962 | 104,972 | 268.9 | 2097 B | 0.99× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 105,088 | 104,999 | 634.6 | 2097 B | 0.99× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 25,445 | 25,450 | 217.2 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 13,287 | 13,248 | 170 | 0 B | 1.92× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 26,994 | 26,885 | 178 | 2096 B | 0.95× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 27,267 | 27,167 | 284.9 | 2096 B | 0.94× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 9,139 | 9,091 | 151.6 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 51,833 | 51,943 | 351.8 | 0 B | 0.18× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 9,363 | 9,310 | 172.2 | 2096 B | 0.98× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 9,192 | 9,176 | 106.6 | 2096 B | 0.99× |

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N64_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N64_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 6,877 | 6,849.1 | 124.32 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 3,298.9 | 3,293 | 72.78 | 0 B | 2.08× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 6,790.5 | 6,780.1 | 41.89 | 560 B | 1.01× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Dense | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 7,225.8 | 7,224.3 | 48.89 | 560 B | 0.95× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 1,980.1 | 1,950.7 | 102.53 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 957.1 | 943.5 | 35.93 | 0 B | 2.07× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 1,803.8 | 1,789.4 | 36.67 | 560 B | 1.09× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Unbalanced | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 1,915.1 | 1,909.8 | 13.76 | 560 B | 1.02× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | **Avx2Kernel** | 1,185.3 | 1,182.3 | 7.03 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ScalarKernel | 3,364.3 | 3,355.4 | 18.75 | 0 B | 0.35× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | ExpandedMul | 1,206 | 1,198.5 | 16.05 | 560 B | 0.99× |
| MultiplicationBenchmarks&lt;Pow2.N64&gt; | Profile=Sparse | Job-MXGXHC .NET 8.0 X64 | — | FixedWidthMul | 1,218.3 | 1,214.2 | 13.34 | 560 B | 0.97× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,704,490 | 1,689,060 | 45,072 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 187,430 | 186,230 | 3,987 | 8.05 KB | 9.07× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 425,920 | 427,070 | 3,351 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 85,500 | 85,130 | 1,422 | 8.05 KB | 5.02× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 114,740 | 114,480 | 750 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 113,540 | 113,670 | 717 | 8.05 KB | 1.01× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,793,800 | 1,799,010 | 17,934 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 182,830 | 181,730 | 3,097 | 8.05 KB | 9.90× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 442,210 | 442,190 | 2,798 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 79,870 | 79,810 | 631 | 8.05 KB | 5.54× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 118,530 | 116,560 | 5,122 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 117,350 | 116,880 | 1,324 | 8.05 KB | 1.00× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 105,548 | 105,008 | 2,679.1 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 18,921 | 18,898 | 130.3 | 2.05 KB | 5.56× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 25,964 | 25,860 | 826.9 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 7,129 | 7,114 | 55.7 | 2.05 KB | 3.64× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 13,365 | 13,386 | 205.1 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 9,755 | 9,585 | 393.8 | 2.05 KB | 1.40× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 126,304 | 126,317 | 675.2 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 19,235 | 19,215 | 144.9 | 2.05 KB | 6.57× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 32,921 | 32,843 | 195.5 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 6,877 | 6,802 | 163.2 | 2.05 KB | 4.83× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 9,545 | 9,498 | 214.8 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 9,635 | 9,534 | 288.4 | 2.05 KB | 1.00× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 6,886.4 | 6,828 | 137.63 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 1,922.8 | 1,915 | 24.53 | 560 B | 3.57× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,834.3 | 1,839.4 | 29.93 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 555.2 | 553.7 | 7.71 | 560 B | 3.32× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,283.6 | 1,284.5 | 14.89 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 1,238.6 | 1,236.4 | 12.2 | 560 B | 1.04× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 6,999.3 | 6,907.3 | 157.01 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 1,930.9 | 1,920.2 | 29.25 | 560 B | 3.60× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,781.2 | 1,763.6 | 53.17 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 560.9 | 558.4 | 8.05 | 560 B | 3.16× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,208.4 | 1,204.1 | 16.59 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 1,312.3 | 1,310.5 | 19.63 | 560 B | 0.92× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 357.84 | 357.04 | 6.465 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 369.33 | 372.21 | 5.777 | 112 B | 0.96× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 99.36 | 98.69 | 2.552 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 107.41 | 107.41 | 1.628 | 112 B | 0.92× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | **BaselineExpanded** | 185.13 | 186.37 | 3.605 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | Expanded | TrialExpanded | 194.74 | 194.93 | 2.298 | 112 B | 0.96× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 345.58 | 344.7 | 5.68 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 354.56 | 353.24 | 5.362 | 112 B | 0.98× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 105.22 | 104.17 | 6.718 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 121.27 | 120.74 | 2.081 | 112 B | 0.86× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 187.03 | 187.01 | 3.61 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-AVRXFM .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 193.17 | 191.88 | 3.053 | 112 B | 0.97× |

### BenchmarkRun-joined-2026-12-03-22-41-56-report.csv

[BenchmarkRun-joined-2026-12-03-22-41-56-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results/BenchmarkRun-joined-2026-12-03-22-41-56-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 3,290,212.5 | 3,292,237.5 | 17,681.043 | 184 B | 1.00× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 805,610.64 | 807,886.33 | 6,429.339 | 6 B | 4.08× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 1,670,712.5 | 1,673,337.5 | 29,263.736 | 8424 B | 1.97× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 1,658,200 | 1,656,887.5 | 19,464.79 | 8424 B | 1.99× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 915.43 | 912.05 | 9.952 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 221.86 | 221.06 | 1.787 | 0 B | 4.13× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 802.56 | 799.34 | 13.921 | 176 B | 1.14× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 825.24 | 822.5 | 18.544 | 176 B | 1.11× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 106,360.94 | 108,561.25 | 3,589.96 | 9 B | 1.00× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 51,879.66 | 51,885.46 | 180.877 | 0 B | 2.09× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 112,922.19 | 113,322.5 | 4,203.142 | 2105 B | 0.96× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 106,411.72 | 106,473.75 | 3,851.043 | 2105 B | 1.02× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 6,643.53 | 6,591.35 | 141.235 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 3,236.63 | 3,232.6 | 30.874 | 0 B | 2.04× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 6,516.59 | 6,521.71 | 77.665 | 560 B | 1.01× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 7,123.01 | 7,433.33 | 437.514 | 561 B | 0.89× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 13,171.79 | 13,182.92 | 60.776 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 3,499.24 | 3,400.27 | 182.397 | 0 B | 3.88× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 9,136.03 | 9,091.44 | 113.566 | 568 B | 1.45× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Dense | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 9,892.98 | 9,879.76 | 71.59 | 568 B | 1.33× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 427,608.2 | 429,351.56 | 5,886.711 | 23 B | 1.00× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 205,742.48 | 205,663.25 | 1,224.254 | 2 B | 2.09× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 431,811.33 | 432,387.5 | 9,923.187 | 8263 B | 0.99× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 440,644.92 | 438,004.69 | 9,208.508 | 8263 B | 0.98× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 204.07 | 204.38 | 4.831 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 90.89 | 90.9 | 0.501 | 0 B | 2.25× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 222.86 | 222.18 | 1.858 | 176 B | 0.92× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 210.73 | 210.56 | 0.978 | 176 B | 0.97× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 26,992.65 | 26,802.77 | 599.366 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 14,408.86 | 14,402.46 | 111.402 | 0 B | 1.86× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 28,328.48 | 28,433.75 | 1,365.848 | 2098 B | 0.94× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 25,639.19 | 25,497.5 | 506.234 | 2096 B | 1.05× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 1,583.55 | 1,583.94 | 1.688 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 1,059.72 | 1,059.67 | 2.356 | 0 B | 1.49× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 1,661.13 | 1,647.93 | 26.014 | 560 B | 0.96× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 1,672.38 | 1,662.52 | 21.965 | 560 B | 0.95× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 2,249.35 | 2,245.06 | 14.341 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 1,131.33 | 1,124.27 | 37.398 | 0 B | 2.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 2,488.72 | 2,456.61 | 126.702 | 568 B | 0.91× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Unbalanced | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 3,605.8 | 3,645.57 | 143.296 | 568 B | 0.62× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 117,562.76 | 118,027.08 | 1,707.393 | 15 B | 1.00× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 807,708.98 | 806,289.84 | 2,766.467 | 6 B | 0.15× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 116,240.1 | 115,296.88 | 2,131.151 | 8255 B | 1.02× |
| MultiplicationBenchmarks&lt;N1024&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 119,422.14 | 120,720.83 | 2,487.445 | 8255 B | 0.98× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 318.02 | 318.27 | 1.228 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 238.54 | 235.95 | 6.696 | 0 B | 1.35× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 330.51 | 326.59 | 7.485 | 176 B | 0.97× |
| MultiplicationBenchmarks&lt;N16&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 317.13 | 316.18 | 2.285 | 176 B | 1.01× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 9,249.8 | 9,267.95 | 154.016 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 51,779.34 | 51,716.44 | 234.685 | 0 B | 0.18× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 9,129.08 | 9,143.11 | 93.75 | 2096 B | 1.01× |
| MultiplicationBenchmarks&lt;N256&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 25,219.09 | 25,275.48 | 225.77 | 2097 B | 0.37× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 1,209.74 | 1,209.51 | 1.86 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 3,289.14 | 3,274.84 | 61.802 | 0 B | 0.37× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 1,248.83 | 1,250.21 | 17.285 | 560 B | 0.97× |
| MultiplicationBenchmarks&lt;N64&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 1,259.22 | 1,246.21 | 25.599 | 560 B | 0.97× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | **Avx2Kernel** | 1,513.16 | 1,513.35 | 5.757 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ScalarKernel | 3,410.45 | 3,407.48 | 26.609 | 0 B | 0.44× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | ExpandedMul | 1,577.73 | 1,558.92 | 54.631 | 568 B | 0.97× |
| MultiplicationBenchmarks&lt;N65&gt; | Profile=Sparse | Job-IKEGAB .NET 8.0 X64 | — | FixedWidthMul | 1,544.19 | 1,535.14 | 22.063 | 568 B | 0.99× |

## R2AnalysisRepeat

### AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv

[AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/R2AnalysisRepeat/results/AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| Radix2TileBenchmarks | Shape=127x127 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 4,609.6 | 4,611.6 | 32.88 | 0 B | — |
| Radix2TileBenchmarks | Shape=128x128 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 4,056.1 | 4,058.4 | 22.13 | 0 B | — |
| Radix2TileBenchmarks | Shape=129x129 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 4,671.3 | 4,654.9 | 66.77 | 0 B | — |
| Radix2TileBenchmarks | Shape=31x31 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 437.8 | 437.4 | 5.77 | 0 B | — |
| Radix2TileBenchmarks | Shape=32x32 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 353.3 | 352.6 | 2.23 | 0 B | — |
| Radix2TileBenchmarks | Shape=33x33 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 533.1 | 531.6 | 5.26 | 0 B | — |
| Radix2TileBenchmarks | Shape=63x63 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 1,377.4 | 1,388.5 | 22.06 | 0 B | — |
| Radix2TileBenchmarks | Shape=64x64 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 1,153.8 | 1,155.4 | 12.17 | 0 B | — |
| Radix2TileBenchmarks | Shape=65x65 | Job-CRAZYZ .NET 8.0 X64 | — | Radix2 | 1,484.3 | 1,484.4 | 9.92 | 0 B | — |

## Radix2Api

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,596,590 | 1,592,340 | 26,363 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 181,800 | 181,220 | 1,571 | 8.05 KB | 8.79× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 121,010 | 120,910 | 1,714 | 8.05 KB | 13.17× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 538,130 | 537,710 | 10,024 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 78,170 | 78,330 | 895 | 8.05 KB | 6.86× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 52,700 | 53,190 | 1,008 | 8.05 KB | 10.11× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,611,230 | 1,614,030 | 24,760 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 190,080 | 187,960 | 6,186 | 8.05 KB | 8.59× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 121,030 | 120,980 | 1,456 | 8.05 KB | 13.34× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 422,570 | 419,890 | 7,052 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 81,210 | 80,040 | 3,360 | 8.05 KB | 5.25× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 51,300 | 51,330 | 395 | 8.05 KB | 8.18× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 106,071 | 105,069 | 2,394.6 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 18,777 | 18,678 | 449.6 | 2.05 KB | 5.63× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 12,513 | 12,438 | 227.8 | 2.05 KB | 8.45× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 9,102 | 9,089 | 187.4 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 8,955 | 8,974 | 82.9 | 2.05 KB | 1.01× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 8,855 | 8,845 | 126 | 2.05 KB | 1.03× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 116,411 | 116,097 | 1,568.3 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 19,306 | 19,388 | 358.7 | 2.05 KB | 5.99× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 12,378 | 12,379 | 103.2 | 2.05 KB | 9.38× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 8,967 | 8,979 | 113.5 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 9,377 | 9,371 | 198.2 | 2.05 KB | 0.96× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 9,207 | 9,180 | 157.6 | 2.05 KB | 0.98× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN257_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN257_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN257_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 127,710 | 127,780 | 1,731 | 2.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 20,420 | 20,380 | 341 | 2.05 KB | 6.27× |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 14,240 | 14,240 | 347 | 2.05 KB | 8.97× |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 120,480 | 119,160 | 4,478 | 2.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 19,810 | 19,790 | 324 | 2.05 KB | 6.02× |
| TrialApiBenchmarks&lt;ApiN257&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 13,760 | 13,610 | 434 | 2.05 KB | 8.76× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 10,364 | 10,372 | 43.4 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 2,003 | 2,002 | 24.1 | 560 B | 5.18× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 1,161 | 1,157 | 20.3 | 560 B | 8.96× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 6,577 | 6,540 | 113.7 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 1,817 | 1,826 | 25.2 | 560 B | 3.58× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 1,179 | 1,182 | 14.2 | 560 B | 5.53× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN65_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN65_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN65_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 9,141 | 9,163 | 163 | 568 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 2,166 | 2,174 | 33.8 | 568 B | 4.21× |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 1,537 | 1,535 | 36.5 | 568 B | 5.97× |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 8,700 | 8,636 | 123.1 | 568 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 2,032 | 2,037 | 21 | 568 B | 4.24× |
| TrialApiBenchmarks&lt;ApiN65&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 1,489 | 1,490 | 16.2 | 568 B | 5.80× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Api/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | **BaselineExpanded** | 348.93 | 350.04 | 3.815 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | TrialExpanded | 353.31 | 352.45 | 5.289 | 112 B | 0.99× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | Expanded | R2Expanded | 91.05 | 90.02 | 2.33 | 112 B | 3.89× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 361.92 | 359.66 | 14.854 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 399.16 | 396.75 | 6.469 | 112 B | 0.91× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-DHGGKK .NET 8.0 X64 | FixedWidth | R2FixedWidth | 91.33 | 91.31 | 1.927 | 112 B | 3.94× |

## Radix2Recursion

### AvxUIntMulBenchmarks.Radix2RecursionBenchmarks-report.csv

[AvxUIntMulBenchmarks.Radix2RecursionBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2Recursion/results/AvxUIntMulBenchmarks.Radix2RecursionBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| Radix2RecursionBenchmarks | Shape=1024x1024 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 194,360 | 193,760 | 2,997.6 | 2 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=1024x1024 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 144,181 | 144,251 | 1,467.6 | 1 B | 1.34× |
| Radix2RecursionBenchmarks | Shape=1024x1024 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 126,210 | 126,049 | 1,041.5 | 1 B | 1.54× |
| Radix2RecursionBenchmarks | Shape=1024x1024 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 129,121 | 128,981 | 1,047.3 | 1 B | 1.50× |
| Radix2RecursionBenchmarks | Shape=1025x257 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 84,137 | 84,348 | 402.5 | 1 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=1025x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 66,289 | 66,219 | 259.5 | 1 B | 1.27× |
| Radix2RecursionBenchmarks | Shape=1025x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 57,628 | 57,565 | 319.9 | 1 B | 1.47× |
| Radix2RecursionBenchmarks | Shape=1025x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 58,630 | 58,703 | 559.4 | 1 B | 1.44× |
| Radix2RecursionBenchmarks | Shape=127x127 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 7,105 | 7,108 | 48.3 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=127x127 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 4,850 | 4,850 | 103.2 | 0 B | 1.47× |
| Radix2RecursionBenchmarks | Shape=127x127 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 4,633 | 4,627 | 33.3 | 0 B | 1.54× |
| Radix2RecursionBenchmarks | Shape=127x127 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 4,604 | 4,604 | 9.2 | 0 B | 1.54× |
| Radix2RecursionBenchmarks | Shape=128x128 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 6,190 | 6,158 | 80.1 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=128x128 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 4,670 | 4,674 | 29.6 | 0 B | 1.32× |
| Radix2RecursionBenchmarks | Shape=128x128 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 4,062 | 4,060 | 45.8 | 0 B | 1.52× |
| Radix2RecursionBenchmarks | Shape=128x128 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 4,122 | 4,114 | 37.3 | 0 B | 1.50× |
| Radix2RecursionBenchmarks | Shape=129x129 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 6,587 | 6,554 | 64.9 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=129x129 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 5,556 | 5,547 | 65.5 | 0 B | 1.18× |
| Radix2RecursionBenchmarks | Shape=129x129 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 4,740 | 4,748 | 37 | 0 B | 1.38× |
| Radix2RecursionBenchmarks | Shape=129x129 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 4,645 | 4,662 | 63.1 | 0 B | 1.41× |
| Radix2RecursionBenchmarks | Shape=256x256 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 19,588 | 19,611 | 172.5 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=256x256 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 14,404 | 14,475 | 198.2 | 0 B | 1.35× |
| Radix2RecursionBenchmarks | Shape=256x256 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 12,356 | 12,364 | 162.5 | 0 B | 1.59× |
| Radix2RecursionBenchmarks | Shape=256x256 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 12,664 | 12,693 | 142.7 | 0 B | 1.55× |
| Radix2RecursionBenchmarks | Shape=257x257 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 20,673 | 20,693 | 358.9 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=257x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 15,647 | 15,662 | 272.2 | 0 B | 1.32× |
| Radix2RecursionBenchmarks | Shape=257x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 13,681 | 13,619 | 319.8 | 0 B | 1.52× |
| Radix2RecursionBenchmarks | Shape=257x257 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 13,942 | 13,904 | 240.9 | 0 B | 1.49× |
| Radix2RecursionBenchmarks | Shape=64x64 | Job-TWEVSX .NET 8.0 X64 | — | **Trial** | 1,802 | 1,800 | 20.1 | 0 B | 1.00× |
| Radix2RecursionBenchmarks | Shape=64x64 | Job-TWEVSX .NET 8.0 X64 | — | Threshold64 | 1,421 | 1,406 | 51.3 | 0 B | 1.28× |
| Radix2RecursionBenchmarks | Shape=64x64 | Job-TWEVSX .NET 8.0 X64 | — | Threshold128 | 1,162 | 1,159 | 51.6 | 0 B | 1.55× |
| Radix2RecursionBenchmarks | Shape=64x64 | Job-TWEVSX .NET 8.0 X64 | — | Threshold256 | 1,127 | 1,133 | 12.7 | 0 B | 1.59× |

## Radix2TilesInitial

### AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv

[AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Radix2TilesInitial/results/AvxUIntMulBenchmarks.Radix2TileBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| Radix2TileBenchmarks | Shape=127x127 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 7,760.46 | 7,746.66 | 38.575 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=127x127 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 4,625.82 | 4,602.35 | 66.945 | 0 B | 1.68× |
| Radix2TileBenchmarks | Shape=128x128 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 6,479.67 | 6,459.8 | 54.195 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=128x128 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 4,080.9 | 4,080.29 | 18.804 | 0 B | 1.58× |
| Radix2TileBenchmarks | Shape=129x129 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 8,318.12 | 8,311.11 | 47.467 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=129x129 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 4,714.33 | 4,702.76 | 58.239 | 0 B | 1.77× |
| Radix2TileBenchmarks | Shape=129x17 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 1,228.86 | 1,227.51 | 11.787 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=129x17 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 805.21 | 798.36 | 18.003 | 0 B | 1.54× |
| Radix2TileBenchmarks | Shape=16x16 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 222.03 | 222.04 | 0.428 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=16x16 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 127.59 | 127.01 | 2.05 | 0 B | 1.75× |
| Radix2TileBenchmarks | Shape=256x16 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 1,749.23 | 1,747.64 | 8.251 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=256x16 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 1,086.6 | 1,085.72 | 10.858 | 0 B | 1.61× |
| Radix2TileBenchmarks | Shape=31x31 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 761.09 | 761.37 | 1.77 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=31x31 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 449.13 | 450.24 | 7.384 | 0 B | 1.69× |
| Radix2TileBenchmarks | Shape=32x32 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 618.82 | 617.48 | 6.91 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=32x32 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 357.08 | 356.95 | 2.644 | 0 B | 1.73× |
| Radix2TileBenchmarks | Shape=33x33 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 745.82 | 712.21 | 81.467 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=33x33 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 538.08 | 535.73 | 6.783 | 0 B | 1.33× |
| Radix2TileBenchmarks | Shape=63x63 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 2,335.78 | 2,334.32 | 15.738 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=63x63 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 1,352.97 | 1,351.62 | 9.336 | 0 B | 1.73× |
| Radix2TileBenchmarks | Shape=64x64 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 2,033.46 | 2,031.84 | 8.074 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=64x64 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 1,149.02 | 1,150.26 | 17.383 | 0 B | 1.77× |
| Radix2TileBenchmarks | Shape=65x65 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 2,036.68 | 2,031.72 | 14.076 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=65x65 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 1,482.62 | 1,483.58 | 7.588 | 0 B | 1.37× |
| Radix2TileBenchmarks | Shape=8x8 | Job-DDMXBT .NET 8.0 X64 | — | **Existing** | 108.68 | 107.68 | 2.846 | 0 B | 1.00× |
| Radix2TileBenchmarks | Shape=8x8 | Job-DDMXBT .NET 8.0 X64 | — | Radix2 | 70.53 | 70.41 | 0.254 | 0 B | 1.53× |

## RemainderSplitPrototype1Repeat

### AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv

[AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitPrototype1Repeat/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| RemainderSplitBenchmarks | Shape=127x127 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 4,611.1 | 4,593.5 | 43.63 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=127x127 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 4,214.6 | 4,212.4 | 13.37 | 0 B | 1.09× |
| RemainderSplitBenchmarks | Shape=127x64 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 2,381.8 | 2,362.1 | 102.52 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=127x64 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 2,114.7 | 2,100 | 61.2 | 0 B | 1.12× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 478.1 | 474.6 | 8.9 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 332.8 | 333.5 | 5.09 | 0 B | 1.42× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 1,356.5 | 1,363 | 33.41 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 1,106.1 | 1,106.4 | 9 | 0 B | 1.23× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 1,113.7 | 1,108 | 22.35 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 1,105.3 | 1,105.6 | 17.32 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=65x65 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 1,477.4 | 1,472.3 | 45.27 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=65x65 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 1,218.9 | 1,221.2 | 18.41 | 0 B | 1.21× |
| RemainderSplitBenchmarks | Shape=99x33 | Job-ROCSKR .NET 8.0 X64 | — | **Current** | 1,111.3 | 1,110.7 | 31.78 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=99x33 | Job-ROCSKR .NET 8.0 X64 | — | MergedColumns | 975.8 | 969.1 | 22.1 | 0 B | 1.15× |

## RemainderSplitPrototype1

### AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv

[AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitPrototype1/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| RemainderSplitBenchmarks | Shape=127x127 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 4,640.4 | 4,634.1 | 97.41 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=127x127 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 4,167.7 | 4,160.7 | 29.19 | 0 B | 1.11× |
| RemainderSplitBenchmarks | Shape=127x64 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 2,295 | 2,284.8 | 36.95 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=127x64 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 2,118.4 | 2,120.2 | 25.19 | 0 B | 1.08× |
| RemainderSplitBenchmarks | Shape=128x128 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 4,168.6 | 4,138 | 99.86 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=128x128 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 4,139.4 | 4,047.2 | 220.3 | 0 B | 1.02× |
| RemainderSplitBenchmarks | Shape=129x129 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 4,698.2 | 4,696.6 | 31.56 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=129x129 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 4,906.4 | 4,790.6 | 288.27 | 0 B | 0.98× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 454 | 452 | 10.45 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 350.7 | 343.9 | 17.55 | 0 B | 1.31× |
| RemainderSplitBenchmarks | Shape=32x32 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 353 | 350.8 | 8.87 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=32x32 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 351.1 | 348.9 | 11.07 | 0 B | 1.01× |
| RemainderSplitBenchmarks | Shape=33x33 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 548.2 | 539.9 | 22.31 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=33x33 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 420.8 | 419.9 | 12.42 | 0 B | 1.29× |
| RemainderSplitBenchmarks | Shape=63x17 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 464 | 460.4 | 9.22 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=63x17 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 426.5 | 413.7 | 28.44 | 0 B | 1.11× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 1,368.8 | 1,354.9 | 33.27 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 1,147 | 1,149.1 | 29.62 | 0 B | 1.18× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 1,091.3 | 1,092.4 | 9.19 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 1,098.9 | 1,096.4 | 14.08 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=65x65 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 1,430.3 | 1,413.7 | 36.22 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=65x65 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 1,274 | 1,286.9 | 25.37 | 0 B | 1.10× |
| RemainderSplitBenchmarks | Shape=99x33 | Job-PKCEMB .NET 8.0 X64 | — | **Current** | 1,091.8 | 1,095.8 | 12.22 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=99x33 | Job-PKCEMB .NET 8.0 X64 | — | MergedColumns | 985.1 | 974.3 | 23.34 | 0 B | 1.12× |

## RemainderSplitR2

### AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv

[AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/RemainderSplitR2/results/AvxUIntMulBenchmarks.RemainderSplitBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| RemainderSplitBenchmarks | Shape=127x127 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 4,630.1 | 4,623.2 | 39.68 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=127x127 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 4,207.1 | 4,204.7 | 39.29 | 0 B | 1.10× |
| RemainderSplitBenchmarks | Shape=128x128 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 4,078.6 | 4,077.3 | 45.97 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=128x128 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 4,099.1 | 4,089.1 | 27.41 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=129x129 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 4,721.1 | 4,716.8 | 48.81 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=129x129 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 4,719 | 4,714.6 | 46.39 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 479.9 | 476.2 | 9.64 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=31x31 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 346 | 346.1 | 4.43 | 0 B | 1.38× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 1,358.2 | 1,366.1 | 21.37 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=63x63 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 1,180.3 | 1,180.3 | 6.63 | 0 B | 1.16× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-AMUXEK .NET 8.0 X64 | — | **Current** | 1,163.4 | 1,158.4 | 22.63 | 0 B | 1.00× |
| RemainderSplitBenchmarks | Shape=64x64 | Job-AMUXEK .NET 8.0 X64 | — | MergedColumns | 1,152.6 | 1,151.8 | 6.37 | 0 B | 1.01× |

## Stage1BaselineRepeat

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage1BaselineRepeat/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NGQPGN .NET 8.0 X64 | — | **Avx2Kernel** | 149,461 | 149,265 | 748.9 | 1 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NGQPGN .NET 8.0 X64 | — | ExpandedMul | 110,411 | 110,176 | 525.3 | 2097 B | 1.35× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NGQPGN .NET 8.0 X64 | — | FixedWidthMul | 109,950 | 110,077 | 600.4 | 2097 B | 1.36× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NGQPGN .NET 8.0 X64 | — | **Avx2Kernel** | 37,661 | 37,565 | 399.8 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NGQPGN .NET 8.0 X64 | — | ExpandedMul | 31,938 | 31,908 | 144.9 | 2096 B | 1.18× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NGQPGN .NET 8.0 X64 | — | FixedWidthMul | 26,098 | 26,082 | 233 | 2096 B | 1.44× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NGQPGN .NET 8.0 X64 | — | **Avx2Kernel** | 9,202 | 9,184 | 65.7 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NGQPGN .NET 8.0 X64 | — | ExpandedMul | 9,449 | 9,443 | 70.2 | 2096 B | 0.97× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NGQPGN .NET 8.0 X64 | — | FixedWidthMul | 9,653 | 9,597 | 192.1 | 2096 B | 0.96× |

## Stage1Repeat

### AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv

[AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage1Repeat/results/AvxUIntMulBenchmarks.MultiplicationBenchmarks_Pow2.N256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NWAKBJ .NET 8.0 X64 | — | **Avx2Kernel** | 112,180 | 110,765 | 3,428.9 | 9 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NWAKBJ .NET 8.0 X64 | — | ExpandedMul | 115,564 | 107,472 | 25,248.6 | 2105 B | 1.03× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Dense | Job-NWAKBJ .NET 8.0 X64 | — | FixedWidthMul | 115,973 | 118,461 | 4,008 | 2105 B | 0.94× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NWAKBJ .NET 8.0 X64 | — | **Avx2Kernel** | 26,491 | 26,357 | 309.5 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NWAKBJ .NET 8.0 X64 | — | ExpandedMul | 25,279 | 25,072 | 923.5 | 2099 B | 1.05× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Unbalanced | Job-NWAKBJ .NET 8.0 X64 | — | FixedWidthMul | 26,222 | 26,235 | 240.4 | 2096 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NWAKBJ .NET 8.0 X64 | — | **Avx2Kernel** | 9,018 | 8,982 | 75.1 | 0 B | 1.00× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NWAKBJ .NET 8.0 X64 | — | ExpandedMul | 37,812 | 38,244 | 1,337.1 | 2097 B | 0.23× |
| MultiplicationBenchmarks&lt;Pow2.N256&gt; | Profile=Sparse | Job-NWAKBJ .NET 8.0 X64 | — | FixedWidthMul | 9,401 | 9,438 | 86.7 | 2096 B | 0.95× |

## Stage2Repeat

### AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv

[AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage2Repeat/results/AvxUIntMulBenchmarks.KaratsubaBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| KaratsubaBenchmarks | Lengths=256x129 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 79,154 | 79,103 | 852 | 1 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x129 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 40,035 | 39,774 | 859.4 | 0 B | 1.99× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 107,746 | 106,817 | 2,634.7 | 1 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x256 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 59,409 | 59,545 | 347.3 | 1 B | 1.79× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 30,852 | 30,863 | 155.6 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=256x64 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 26,152 | 26,150 | 160.1 | 0 B | 1.18× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 11,743,279 | 11,722,392 | 48,790.3 | 61 B | 1.00× |
| KaratsubaBenchmarks | Lengths=4096x1024 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 2,180,059 | 2,176,631 | 9,464.5 | 15 B | 5.39× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 27,011,829 | 26,814,875 | 425,052.1 | 112 B | 1.00× |
| KaratsubaBenchmarks | Lengths=4096x4096 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 4,969,362 | 4,962,444 | 32,166.8 | 46 B | 5.40× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-JRYSZO .NET 8.0 X64 | — | **Avx2Schoolbook** | 6,909 | 6,898 | 27.6 | 0 B | 1.00× |
| KaratsubaBenchmarks | Lengths=64x64 | Job-JRYSZO .NET 8.0 X64 | — | Karatsuba64 | 6,432 | 6,397 | 74.8 | 0 B | 1.08× |

## Stage3ApiFinal

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,930,520 | 1,927,990 | 16,452 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 184,380 | 184,670 | 1,413 | 8.05 KB | 10.44× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 500,220 | 500,250 | 2,198 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 79,630 | 79,340 | 954 | 8.05 KB | 6.31× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 114,230 | 114,130 | 574 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 114,270 | 114,370 | 704 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,887,330 | 1,884,870 | 5,993 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 184,950 | 184,720 | 1,499 | 8.05 KB | 10.20× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 510,840 | 510,660 | 2,021 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 79,660 | 78,920 | 1,413 | 8.05 KB | 6.47× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 116,590 | 113,870 | 7,731 | 8.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 114,590 | 113,580 | 2,867 | 8.05 KB | 1.00× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN256_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 119,231 | 118,676 | 1,842 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 19,991 | 19,851 | 372.4 | 2.05 KB | 5.98× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 29,742 | 29,633 | 323.1 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 6,813 | 6,796 | 74.3 | 2.05 KB | 4.36× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 9,757 | 9,576 | 399.3 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 9,640 | 9,628 | 127.4 | 2.05 KB | 0.99× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 105,104 | 105,171 | 776.5 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 19,890 | 19,840 | 136.8 | 2.05 KB | 5.30× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 28,718 | 28,598 | 479.7 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 6,704 | 6,710 | 104.6 | 2.05 KB | 4.26× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 9,921 | 9,904 | 186.8 | 2.05 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN256&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 9,524 | 9,538 | 79.5 | 2.05 KB | 1.04× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN64_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 12,174.4 | 12,195.9 | 94.09 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 2,085.2 | 1,994.4 | 194.69 | 560 B | 6.12× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,846.1 | 1,842.4 | 18.64 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 568.8 | 568.2 | 5.48 | 560 B | 3.24× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,238.9 | 1,234.4 | 12.67 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 1,274.3 | 1,273 | 14.61 | 560 B | 0.97× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 7,856.8 | 7,844.9 | 80.48 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 1,925.1 | 1,917.1 | 22.35 | 560 B | 4.09× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,787.4 | 1,778.5 | 31.86 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 581.4 | 580.5 | 2.47 | 560 B | 3.06× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 1,256.9 | 1,252.2 | 13.17 | 560 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN64&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 1,283 | 1,277.6 | 19.01 | 560 B | 0.98× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 377.24 | 370.98 | 19.564 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 370 | 367.27 | 11.471 | 112 B | 1.01× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 105.29 | 105.52 | 0.809 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 99.99 | 99.8 | 1.159 | 112 B | 1.06× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | **BaselineExpanded** | 189.5 | 189.31 | 1.048 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | Expanded | TrialExpanded | 212.33 | 206.35 | 26.929 | 112 B | 0.92× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 352.41 | 350.63 | 5.937 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 393.13 | 391.92 | 9.087 | 112 B | 0.89× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 99.62 | 99.41 | 1.066 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 103.27 | 104.06 | 2.173 | 112 B | 0.96× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 205.03 | 196.17 | 21.587 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-UTZARF .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 188.38 | 188.4 | 1.046 | 112 B | 1.04× |

## Stage3ApiRepeat

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiRepeat/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN1024_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | Expanded | **BaselineExpanded** | 1,973,400 | 1,960,800 | 32,680 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | Expanded | TrialExpanded | 185,500 | 185,900 | 2,940 | 8.05 KB | 10.55× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 2,200,600 | 2,196,400 | 15,520 | 8.06 KB | 1.00× |
| TrialApiBenchmarks&lt;ApiN1024&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 183,100 | 182,800 | 1,760 | 8.05 KB | 12.02× |

### AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv

[AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiRepeat/results/AvxUIntMulBenchmarks.TrialApiBenchmarks_ApiN8_-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | Expanded | **BaselineExpanded** | 348.05 | 346.29 | 4.563 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | Expanded | TrialExpanded | 374 | 374.32 | 3.343 | 112 B | 0.93× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-XMLDBU .NET 8.0 X64 | Expanded | **BaselineExpanded** | 99.78 | 99.93 | 1.761 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-XMLDBU .NET 8.0 X64 | Expanded | TrialExpanded | 97.5 | 96.95 | 1.616 | 112 B | 1.03× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-XMLDBU .NET 8.0 X64 | Expanded | **BaselineExpanded** | 179.72 | 178.99 | 2.881 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-XMLDBU .NET 8.0 X64 | Expanded | TrialExpanded | 179.58 | 179.43 | 1.646 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 341.89 | 341.89 | 1.865 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Dense | Job-XMLDBU .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 337.46 | 336.14 | 4.059 | 112 B | 1.02× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-XMLDBU .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 99.68 | 98.97 | 2.567 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Unbalanced | Job-XMLDBU .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 97.99 | 97.65 | 1.127 | 112 B | 1.01× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-XMLDBU .NET 8.0 X64 | FixedWidth | **BaselineFixedWidth** | 180.48 | 180.32 | 2.66 | 112 B | 1.00× |
| TrialApiBenchmarks&lt;ApiN8&gt; | Profile=Sparse | Job-XMLDBU .NET 8.0 X64 | FixedWidth | TrialFixedWidth | 181.41 | 181.14 | 2.659 | 112 B | 1.00× |

## UnbalancedBlockPrototype3Repeat

### AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv

[AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/UnbalancedBlockPrototype3Repeat/results/AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| UnbalancedBlockBenchmarks | Shape=1024x1024 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 126,700 | 126,330 | 919 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x1024 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 126,730 | 126,510 | 1,093 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x255 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 69,810 | 69,750 | 405 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x255 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 55,530 | 55,380 | 1,016 | 1 B | 1.26× |
| UnbalancedBlockBenchmarks | Shape=1024x256 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 51,930 | 52,110 | 1,481 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x256 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 51,210 | 51,090 | 1,317 | 0 B | 1.02× |
| UnbalancedBlockBenchmarks | Shape=1024x257 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 53,540 | 53,550 | 1,104 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x257 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 55,990 | 55,930 | 1,536 | 1 B | 0.96× |
| UnbalancedBlockBenchmarks | Shape=1025x257 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 54,560 | 54,660 | 842 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1025x257 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 53,720 | 53,820 | 673 | 1 B | 1.02× |
| UnbalancedBlockBenchmarks | Shape=2048x511 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 209,170 | 209,840 | 4,000 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x511 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 161,770 | 161,850 | 1,871 | 2 B | 1.30× |
| UnbalancedBlockBenchmarks | Shape=2048x512 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 158,420 | 158,420 | 1,327 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x512 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 162,120 | 161,020 | 5,088 | 2 B | 0.98× |
| UnbalancedBlockBenchmarks | Shape=2048x513 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 162,260 | 162,400 | 3,096 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x513 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 169,090 | 166,320 | 6,605 | 2 B | 0.98× |
| UnbalancedBlockBenchmarks | Shape=511x255 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 35,300 | 35,270 | 573 | 0 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=511x255 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 27,370 | 27,420 | 708 | 0 B | 1.29× |
| UnbalancedBlockBenchmarks | Shape=512x255 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 35,400 | 35,110 | 1,204 | 0 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=512x255 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 28,140 | 28,150 | 222 | 0 B | 1.25× |
| UnbalancedBlockBenchmarks | Shape=768x255 | Job-TOWHZK .NET 8.0 X64 | — | **PowerOfTwo** | 52,060 | 51,700 | 1,457 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=768x255 | Job-TOWHZK .NET 8.0 X64 | — | ShortOperand | 40,140 | 39,810 | 764 | 0 B | 1.30× |

## UnbalancedBlockPrototype3

### AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv

[AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv](../AvxUIntMulBenchmarks/bin/Release/net8.0/UnbalancedBlockPrototype3/results/AvxUIntMulBenchmarks.UnbalancedBlockBenchmarks-report.csv)

| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |
| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| UnbalancedBlockBenchmarks | Shape=1024x1024 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 126,570 | 126,090 | 1,552 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x1024 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 126,100 | 126,810 | 1,788 | 1 B | 0.99× |
| UnbalancedBlockBenchmarks | Shape=1024x255 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 67,820 | 68,140 | 1,038 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x255 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 52,990 | 52,810 | 598 | 1 B | 1.29× |
| UnbalancedBlockBenchmarks | Shape=1024x256 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 51,710 | 50,870 | 1,849 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x256 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 51,360 | 51,540 | 947 | 0 B | 0.99× |
| UnbalancedBlockBenchmarks | Shape=1024x257 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 53,030 | 53,070 | 775 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1024x257 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 54,270 | 54,380 | 686 | 1 B | 0.98× |
| UnbalancedBlockBenchmarks | Shape=1025x257 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 52,010 | 51,920 | 656 | 1 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=1025x257 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 53,890 | 53,560 | 1,125 | 1 B | 0.97× |
| UnbalancedBlockBenchmarks | Shape=2048x511 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 207,610 | 206,200 | 4,371 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x511 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 160,990 | 161,250 | 2,708 | 2 B | 1.28× |
| UnbalancedBlockBenchmarks | Shape=2048x512 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 157,830 | 156,740 | 3,227 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x512 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 155,210 | 155,220 | 1,375 | 2 B | 1.01× |
| UnbalancedBlockBenchmarks | Shape=2048x513 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 159,170 | 158,960 | 2,361 | 2 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=2048x513 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 163,440 | 164,020 | 1,902 | 2 B | 0.97× |
| UnbalancedBlockBenchmarks | Shape=511x255 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 35,150 | 35,060 | 430 | 0 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=511x255 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 26,790 | 26,780 | 221 | 0 B | 1.31× |
| UnbalancedBlockBenchmarks | Shape=512x255 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 33,520 | 33,640 | 472 | 0 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=512x255 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 26,550 | 26,480 | 317 | 0 B | 1.27× |
| UnbalancedBlockBenchmarks | Shape=768x255 | Job-KJXRTH .NET 8.0 X64 | — | **PowerOfTwo** | 51,180 | 51,030 | 1,192 | 0 B | 1.00× |
| UnbalancedBlockBenchmarks | Shape=768x255 | Job-KJXRTH .NET 8.0 X64 | — | ShortOperand | 40,230 | 39,990 | 1,107 | 0 B | 1.28× |
