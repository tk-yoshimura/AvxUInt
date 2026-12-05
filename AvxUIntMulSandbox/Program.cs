extern alias R2;
using AvxUInt;
using AvxUIntMulSandbox;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using static AvxUIntMulSandbox.LimbData;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;

if (!Avx2.IsSupported || !Lzcnt.IsSupported) {
    Console.Error.WriteLine("The baseline requires AVX2 and LZCNT.");
    return 2;
}

if (args is ["--verify-r2"]) {
    Radix2Checks.Verify();
    return 0;
}

if (args is ["--verify-remainder"]) {
    RemainderTileExperiment.Verify();
    return 0;
}
if (args is ["--benchmark-remainder"] or ["--benchmark-remainder", "--spare"]) {
    RemainderTileExperiment.Benchmark(spareLimbs: args.Length == 2 ? 8 : 0);
    return 0;
}
if (args is ["--benchmark-comparison"]) {
    ComparisonExperiment.Benchmark();
    return 0;
}
if (args is ["--benchmark-conversion"]) {
    ConversionExperiment.Benchmark();
    return 0;
}
if (args is ["--benchmark-division"]) {
    DivisionExperiment.Benchmark();
    return 0;
}
if (args is ["--benchmark-buffers"]) {
    BufferExperiment.Benchmark();
    return 0;
}

(string Name, Multiply Kernel)[] kernels = [
    ("AVX2 baseline", UIntUtil.Fma),
    ("AvxUIntR2", Radix2Multiplier.Multiply),
    ("Scalar schoolbook", ScalarSchoolbook.Multiply),
    ("Blocked AVX2 16x4", new BlockedAvx2Multiplier(16, 4).Multiply),
    ("Blocked AVX2 32x8", new BlockedAvx2Multiplier(32, 8).Multiply),
    ("Blocked AVX2 64x16", new BlockedAvx2Multiplier(64, 16).Multiply),
    ("Blocked AVX2 128x16", new BlockedAvx2Multiplier(128, 16).Multiply),
    ("Karatsuba cutoff 16", new KaratsubaMultiplier(16).Multiply),
    ("Karatsuba cutoff 32", new KaratsubaMultiplier(32).Multiply),
    ("Karatsuba cutoff 64", new KaratsubaMultiplier(64).Multiply),
    ("Karatsuba cutoff 128", new KaratsubaMultiplier(128).Multiply),
    ("Blocked Karatsuba cutoff 64", new KaratsubaMultiplier(64, new(128, 16)).Multiply),
    ("Blocked Karatsuba cutoff 128", new KaratsubaMultiplier(128, new(128, 16)).Multiply),
    ("Blocked Karatsuba cutoff 256", new KaratsubaMultiplier(256, new(128, 16)).Multiply),
    ("Blocked Karatsuba narrow block", new KaratsubaMultiplier(128, new(128, 16), 75).Multiply),
    ("Blocked Karatsuba wide block", new KaratsubaMultiplier(128, new(128, 16), 125).Multiply),
    ("Blocked Karatsuba pooled", new KaratsubaMultiplier(128, new(128, 16), usePooledScratch: true).Multiply),
];

(int Left, int Right)[] sizes = [
    (1, 1), (2, 1), (3, 2),
    (7, 8), (8, 9), (15, 16), (16, 17), (17, 17), (31, 32), (32, 33), (33, 33),
    (63, 64), (64, 65), (65, 65), (65, 3), (128, 32), (127, 128), (128, 129), (129, 129),
    (254, 128), (255, 128), (257, 128),
    (256, 256), (257, 257), (513, 128), (1024, 256), (1024, 1024),
];
if (args.Length != 0) {
    if (args.Length != 2 || !int.TryParse(args[0], out int leftLength) ||
        !int.TryParse(args[1], out int rightLength) || leftLength < 1 || rightLength < 1 ||
        (long)leftLength + rightLength > int.MaxValue / sizeof(uint)) {
        Console.Error.WriteLine("Usage: AvxUIntMulSandbox [--verify-r2 | --verify-remainder | --benchmark-remainder [--spare] | --benchmark-comparison | --benchmark-conversion | --benchmark-division | --benchmark-buffers | <left limbs> <right limbs>]");
        return 2;
    }
    sizes = [(leftLength, rightLength)];
}
int checks = 0;
foreach ((int leftLength, int rightLength) in sizes) {
    Random random = new(Seed);
    uint[] left = RandomLimbs(random, leftLength);
    uint[] right = RandomLimbs(random, rightLength);
    VerifyPair("dense", left, right);
    VerifyPair("zero", new uint[leftLength], right);

    uint[] sparseLeft = new uint[leftLength], sparseRight = new uint[rightLength];
    sparseLeft[0] = left[0];
    sparseLeft[^1] = left[^1];
    sparseRight[0] = right[0];
    sparseRight[^1] = right[^1];
    VerifyPair("sparse", sparseLeft, sparseRight);

    uint[] paddedLeft = (uint[])left.Clone(), paddedRight = (uint[])right.Clone();
    Array.Clear(paddedLeft, (leftLength + 1) / 2, leftLength / 2);
    Array.Clear(paddedRight, (rightLength + 1) / 2, rightLength / 2);
    VerifyPair("leading zeros", paddedLeft, paddedRight);

    Array.Fill(left, uint.MaxValue);
    Array.Fill(right, uint.MaxValue);
    VerifyPair("all bits set", left, right);
}

if (args.Length == 0) {
    foreach (int length in new[] { 32, 128 }) {
        uint[] lowerHalfMax = new uint[length];
        Array.Fill(lowerHalfMax, uint.MaxValue);
        uint[] power = new uint[length + 1];
        power[^1] = 1;
        uint[] powerPlus = (uint[])power.Clone();
        powerPlus[0] = 1;
        Verify("width boundary, fits exactly", lowerHalfMax, powerPlus, 2 * length);
        powerPlus[0] = 2;
        Verify("width boundary, high limb nonzero", lowerHalfMax, powerPlus, 2 * length);
        Verify("width boundary, exceeds by one", power, power, 2 * length);
    }

    uint[] longPower = new uint[257], shortPower = new uint[128];
    longPower[^1] = 1;
    shortPower[^1] = 1;
    Verify("unbalanced width boundary, fits exactly", longPower, shortPower, 384);
    longPower[^1] = uint.MaxValue;
    shortPower[^1] = uint.MaxValue;
    Verify("unbalanced width boundary, high limb nonzero", longPower, shortPower, 384);

    uint[] positiveDifference = new uint[256];
    positiveDifference[0] = 1;
    positiveDifference[127] = 1;
    positiveDifference[255] = 2;
    uint[] negativeDifference = new uint[256];
    positiveDifference.AsSpan(128).CopyTo(negativeDifference);
    positiveDifference.AsSpan(0, 128).CopyTo(negativeDifference.AsSpan(128));
    uint[] equalHalves = new uint[256];
    Array.Fill(equalHalves, uint.MaxValue);
    foreach (uint[] left in new[] { positiveDifference, negativeDifference, equalHalves }) {
        foreach (uint[] right in new[] { positiveDifference, negativeDifference, equalHalves }) {
            VerifyPair("half differences and long borrow", left, right);
        }
    }

    Random random = new(Seed);
    for (int i = 0; i < 32; i++) {
        int rightLength = random.Next(16, 260);
        int leftLength = random.Next(rightLength, 4 * rightLength);
        VerifyPair("random split and block lengths", RandomLimbs(random, leftLength), RandomLimbs(random, rightLength));
    }
}

Console.WriteLine($"Passed {checks} checks across {kernels.Length} kernels (seed {Seed}).");
return 0;

void VerifyPair(string name, uint[] left, uint[] right) {
    int fullWidth = left.Length + right.Length;
    int[] widths = [fullWidth, fullWidth - 1, Math.Max(left.Length, right.Length)];
    foreach (int width in widths.Distinct()) {
        Verify(name, left, right, width);
        Verify(name + ", swapped", right, left, width);
    }
}

void Verify(string scenario, uint[] left, uint[] right, int width) {
    BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
    bool expectedOverflow = expected.GetBitLength() > 32L * width;
    foreach ((string name, Multiply kernel) in kernels) {
        uint[] destination = new uint[width];
        uint[] leftInput = (uint[])left.Clone(), rightInput = (uint[])right.Clone();
        bool overflow = false;
        try {
            kernel(destination, leftInput, rightInput);
        }
        catch (OverflowException) {
            overflow = true;
        }

        string context = $"{name}, {scenario}, {left.Length} x {right.Length} -> {width} limbs";
        if (overflow != expectedOverflow) {
            throw new InvalidOperationException($"{context}: expected overflow {expectedOverflow}, got {overflow}.");
        }
        if (!overflow && ToBigInteger(destination) != expected) {
            throw new InvalidOperationException($"{context}: product differs from BigInteger.");
        }
        if (!leftInput.AsSpan().SequenceEqual(left) || !rightInput.AsSpan().SequenceEqual(right)) {
            throw new InvalidOperationException($"{context}: input was modified.");
        }
        checks++;
    }
}

// Write the product into a zeroed destination, throwing if it does not fit.
// The inputs are little-endian 32-bit limbs and must remain untouched.
internal delegate void Multiply(uint[] destination, uint[] left, uint[] right);
