using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("AvxUInt")]
[assembly: AssemblyDescription("AVX Accelerated BigUInt Arithmetic Implements")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("AvxUInt")]
[assembly: AssemblyCopyright("Copyright © T.Yoshimura 2023-2024")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

[assembly: ComVisible(false)]
[assembly: Guid("3e85e9ad-8083-4434-9a33-92a09eedcd82")]
[assembly: AssemblyVersion("1.0.1.*")]
[assembly: InternalsVisibleTo("AvxUIntTest")]

#if AVXUINT_R2
[assembly: InternalsVisibleTo("AvxUIntMulBenchmarks")]
[assembly: InternalsVisibleTo("AvxUIntMulSandbox")]
#endif
