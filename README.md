# AvxUInt
 AVX Accelerated BigUInt Arithmetic Implements

## Requirement
 .NET 8.0

## Usage
```csharp
BigUInt<N4> v1 = "74607431768211455";
BigUInt<N4> v2 = "3402823669209384634633746074";

BigUInt<N4> v3 = v1 + v2;
```

## Library project references

The library projects share the `BigUInt` sources under `AvxUIntR2` and compile their own `UIntUtil` directory. Choose one `ProjectReference` in each consuming `.csproj`. Both library projects expose the `AvxUInt` namespace and the `BigUInt<N>` API.

| Multiplication | Project reference |
| --- | --- |
| Original AVX2 | `<ProjectReference Include="../AvxUInt/AvxUInt.csproj" />` |
| Radix-2 AVX2 with Karatsuba | `<ProjectReference Include="../AvxUIntR2/AvxUIntR2.csproj" />` |

The paths are relative to the consuming project. Projects that pass `BigUInt<N>` values to each other need to reference the same library assembly. For a side-by-side comparison in one project, use project reference aliases, as in `AvxUIntMulBenchmarks`.

`AvxUIntTest` references `AvxUInt` by default. Set `AvxUIntProjectReference` on the test project or command line to run the same tests against R2.

```powershell
dotnet test AvxUIntTest -c Release
dotnet test AvxUIntTest -c Release -p:AvxUIntProjectReference=../AvxUIntR2/AvxUIntR2.csproj
```

## AvxUIntR2 benchmarks

```powershell
dotnet build AvxUIntR2 -c Release
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*Radix2TileBenchmarks*' '*Radix2RecursionBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*RemainderSplitBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*AdjacentWindowTileBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*UnbalancedBlockBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*TrialApiBenchmarks*'
```

## Multiplication sandbox

`AvxUIntMulSandbox` compares the linked AVX2 baseline, `AvxUIntR2`, and experimental kernels against `BigInteger` using the same deterministic inputs and output widths. Use `--verify-r2` to check the R2 tile paths, recursion, overflow, and public API directly. The sandbox requires AVX2 and LZCNT.

```powershell
dotnet run --project AvxUIntMulSandbox -c Release
dotnet run --project AvxUIntMulSandbox -c Release -- 64 65
dotnet run --project AvxUIntMulSandbox -c Release -- --verify-r2
```

The two numeric arguments set the input lengths in 32-bit limbs. To try another kernel, add its source under `AvxUIntMulSandbox` and register it in the `kernels` list in `Program.cs`. Put adopted kernels in `AvxUIntR2` and keep their standalone correctness checks in the sandbox.

## Multiplication benchmarks

`AvxUIntMulBenchmarks` measures the existing AVX2 and scalar kernels with a reused output buffer, and the public `Mul<M>` and `Mul` APIs with result allocation. Benchmark setup checks every product against `BigInteger`.

```powershell
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*MultiplicationBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*MultiplicationBenchmarks*N256*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*AvxUIntMulBenchmarks.KaratsubaBenchmarks*'
```

The Karatsuba suite compares the existing AVX2 kernel with four recursion cutoffs on dense, balanced and unbalanced inputs. It reuses output and work buffers between timed operations.

The blocked kernel and hybrid Karatsuba have separate benchmark suites. The API suite compares `AvxUInt` with `AvxUIntMulTrial`, which compiles the same public API sources with the candidate multiplication path. Use `--verify-api` to check the trial API's width boundaries and concurrent calls.

```powershell
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*BlockedAvx2Benchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*HybridKaratsubaBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*TrialApiBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --verify-api
```

BenchmarkDotNet writes CSV and Markdown reports under `AvxUIntMulBenchmarks/bin/Release/net8.0/BenchmarkDotNet.Artifacts/results`.

To regenerate [the combined Markdown report](docs/benchmark-results.md) from saved results, run:

```powershell
dotnet run --project AvxUIntMulBenchmarks -c Release -- --report
dotnet run --project AvxUIntMulBenchmarks -c Release -- --report AvxUIntMulBenchmarks/bin/Release/net8.0/Stage3ApiFinal
```

With no paths, the command reads the `results` subfolders beside the benchmark binary. Pass one or more artifact directories or CSV files to limit the report. The command groups comparisons within each CSV and writes `docs/benchmark-results.md`.

## Licence
[MIT](https://github.com/tk-yoshimura/AvxUInt/blob/main/LICENSE)

## Author

[tk-yoshimura](https://github.com/tk-yoshimura)
