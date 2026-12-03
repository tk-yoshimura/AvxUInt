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

## AvxUIntR2

`AvxUIntR2` is the .NET 8 library with radix-2 AVX2 multiplication. It exposes the same `AvxUInt` namespace and `BigUInt<N>` API. Reference `AvxUIntR2/AvxUIntR2.csproj` as the library project.

```powershell
dotnet build AvxUIntR2 -c Release
dotnet run --project AvxUIntMulBenchmarks -c Release -- --verify-r2
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*Radix2TileBenchmarks*' '*Radix2RecursionBenchmarks*'
dotnet run --project AvxUIntMulBenchmarks -c Release -- --filter '*TrialApiBenchmarks*'
```

## Multiplication sandbox

`AvxUIntMulSandbox` compiles the existing AVX2 multiplication kernel from linked source files and compares it with a scalar schoolbook implementation. Both kernels receive the same deterministic inputs and output widths. `BigInteger` checks the product and expected overflow. The baseline requires AVX2 and LZCNT.

```powershell
dotnet run --project AvxUIntMulSandbox -c Release
dotnet run --project AvxUIntMulSandbox -c Release -- 64 65
```

The optional arguments set the input lengths in 32-bit limbs. To try another kernel, add its source under `AvxUIntMulSandbox` and register it in the `kernels` list in `Program.cs`.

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
