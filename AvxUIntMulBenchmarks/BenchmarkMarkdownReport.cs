using System.Globalization;
using System.Reflection;
using System.Text;
using BenchmarkDotNet.Attributes;
using MalformedLineException = Microsoft.VisualBasic.FileIO.MalformedLineException;
using TextFieldParser = Microsoft.VisualBasic.FileIO.TextFieldParser;

namespace AvxUIntMulBenchmarks {
    internal static class BenchmarkMarkdownReport {
        private const string ReportSuffix = "-report.csv";
        private const string BenchmarkNamespace = "AvxUIntMulBenchmarks.";

        internal static int Run(string[] inputs) {
            try {
                string root = FindRepositoryRoot();
                string output = Path.Combine(root, "docs", "benchmark-results.md");
                string[] files = FindReports(inputs);
                if (files.Length == 0) {
                    Console.Error.WriteLine("No BenchmarkDotNet CSV reports found. Run a benchmark or supply a report file or directory.");
                    return 1;
                }

                var benchmarks = GetBenchmarkDefinitions();
                Report[] reports = files.Select(path => ReadReport(path, benchmarks)).ToArray();
                WriteReport(output, reports);
                Console.WriteLine($"Wrote {output} ({reports.Length} CSV files, {reports.Sum(report => report.Rows.Length)} measurements).");
                return 0;
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException or
                ArgumentException or MalformedLineException) {
                Console.Error.WriteLine($"Could not generate benchmark report: {error.Message}");
                return 1;
            }
        }

        private static string FindRepositoryRoot() {
            foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() }) {
                for (DirectoryInfo? directory = new(start); directory is not null; directory = directory.Parent) {
                    if (File.Exists(Path.Combine(directory.FullName, "AvxUInt.sln"))) {
                        return directory.FullName;
                    }
                }
            }
            throw new DirectoryNotFoundException("AvxUInt.sln was not found above the benchmark binary or the working directory.");
        }

        private static string[] FindReports(string[] inputs) {
            var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            if (inputs.Length == 0) {
                return Directory.EnumerateDirectories(AppContext.BaseDirectory)
                    .Select(directory => Path.Combine(directory, "results"))
                    .Where(Directory.Exists)
                    .SelectMany(directory => Directory.EnumerateFiles(directory, "*" + ReportSuffix))
                    .Order(comparer)
                    .ToArray();
            }

            HashSet<string> files = new(comparer);
            foreach (string input in inputs) {
                string path = Path.GetFullPath(input);
                if (Directory.Exists(path)) {
                    files.UnionWith(Directory.EnumerateFiles(path, "*" + ReportSuffix, SearchOption.AllDirectories));
                }
                else if (File.Exists(path) && path.EndsWith(ReportSuffix, StringComparison.OrdinalIgnoreCase)) {
                    files.Add(path);
                }
                else {
                    throw new FileNotFoundException($"Expected a BenchmarkDotNet report or directory at '{path}'.");
                }
            }
            return files.Order(comparer).ToArray();
        }

        private static Dictionary<string, BenchmarkDefinition> GetBenchmarkDefinitions() {
            Dictionary<string, BenchmarkDefinition> definitions = new(StringComparer.Ordinal);
            foreach (Type type in typeof(BenchmarkMarkdownReport).Assembly.GetTypes()) {
                Dictionary<string, MethodDefinition> methods = new(StringComparer.Ordinal);
                foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)) {
                    if (method.GetCustomAttribute<BenchmarkAttribute>() is BenchmarkAttribute benchmark) {
                        string categories = string.Join(", ", method.GetCustomAttributes<BenchmarkCategoryAttribute>()
                            .SelectMany(attribute => attribute.Categories).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
                        methods.Add(method.Name, new MethodDefinition(categories, benchmark.Baseline));
                    }
                }
                if (methods.Count != 0) {
                    string[] parameters = type.GetProperties().Where(property =>
                        property.IsDefined(typeof(ParamsAttribute), inherit: true) ||
                        property.IsDefined(typeof(ParamsSourceAttribute), inherit: true) ||
                        property.IsDefined(typeof(ParamsAllValuesAttribute), inherit: true))
                        .Select(property => property.Name).ToArray();
                    definitions.Add(type.Name.Split('`')[0], new BenchmarkDefinition(methods, parameters));
                }
            }
            return definitions;
        }

        private static Report ReadReport(string path, Dictionary<string, BenchmarkDefinition> definitions) {
            using TextFieldParser parser = new(path, Encoding.UTF8);
            parser.SetDelimiters(",");
            string fileType = GetBenchmarkName(Path.GetFileName(path)[..^ReportSuffix.Length]);
            string[] headers = parser.ReadFields() ?? [];
            var columns = headers.Select((name, index) => (name, index)).ToDictionary(column => column.name, column => column.index);
            if (!columns.ContainsKey("Method") || !columns.ContainsKey("Mean")) {
                throw new InvalidDataException($"Missing Method or Mean column in '{path}'.");
            }

            List<Measurement> measurements = [];
            while (!parser.EndOfData) {
                string[] fields = parser.ReadFields() ?? [];
                if (fields.Length != headers.Length) {
                    throw new InvalidDataException($"Column count differs from the header in '{path}'.");
                }
                string Read(string name) => columns.TryGetValue(name, out int index) ? fields[index] : "";

                string method = Read("Method");
                if (method.Length == 0) {
                    throw new InvalidDataException($"Missing method name in '{path}'.");
                }
                string type = Read("Type");
                type = type.Length == 0 ? fileType : GetBenchmarkName(type);
                definitions.TryGetValue(type.Split('<')[0], out BenchmarkDefinition? benchmark);
                MethodDefinition? definition = benchmark?.Methods.GetValueOrDefault(method);
                string[] parameters = benchmark?.Parameters ?? ["Profile", "Shape", "Lengths"];
                string input = string.Join(", ", parameters.Append("Arguments").Select(name => (Name: name, Value: Read(name)))
                    .Where(parameter => parameter.Value.Length > 0 && parameter.Value != "Default")
                    .Select(parameter => $"{parameter.Name}={parameter.Value}"));
                string job = Read("Job");
                string runtime = string.Join(" ", new[] { Read("Runtime"), Read("Platform") }.Where(value => value.Length > 0));
                measurements.Add(new Measurement(type, input, job, runtime, definition?.Categories ?? Read("Categories"),
                    method, definition?.Baseline == true, InNanoseconds(Read("Mean")), InNanoseconds(Read("Median")),
                    InNanoseconds(Read("StdDev")), Read("Allocated")));
            }
            if (measurements.Count == 0) {
                throw new InvalidDataException($"No measurements in '{path}'.");
            }

            List<Result> rows = [];
            foreach (var group in measurements.GroupBy(row => (row.Type, row.Input, row.Job, row.Runtime, row.Category))) {
                Measurement[] baselines = group.Where(row => row.Baseline).Take(2).ToArray();
                double? baseline = baselines.Length == 1 ? baselines[0].Median : null;
                rows.AddRange(group.Select(row => new Result(row, baseline is > 0 && row.Median is > 0 ? baseline / row.Median : null)));
            }
            DirectoryInfo directory = new(Path.GetDirectoryName(path)!);
            string run = directory.Name.Equals("results", StringComparison.OrdinalIgnoreCase) && directory.Parent is not null
                ? directory.Parent.Name : directory.Name;
            return new Report(path, run, rows.ToArray());
        }

        private static string GetBenchmarkName(string name) {
            if (name.StartsWith(BenchmarkNamespace, StringComparison.Ordinal)) {
                name = name[BenchmarkNamespace.Length..];
            }
            int separator = name.IndexOf('_');
            return separator >= 0 && name.EndsWith('_')
                ? $"{name[..separator]}<{name[(separator + 1)..^1]}>" : name;
        }

        private static double? InNanoseconds(string value) {
            if (value is "" or "NA" or "N/A" or "-") {
                return null;
            }
            int separator = value.LastIndexOf(' ');
            if (separator < 0 || !double.TryParse(value.AsSpan(0, separator), NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out double number) || !double.IsFinite(number)) {
                throw new FormatException($"Unexpected time value '{value}'.");
            }
            return value[(separator + 1)..] switch {
                "ps" => number / 1_000,
                "ns" => number,
                "us" or "μs" or "µs" => number * 1_000,
                "ms" => number * 1_000_000,
                "s" => number * 1_000_000_000,
                _ => throw new FormatException($"Unexpected time unit in '{value}'."),
            };
        }

        private static void WriteReport(string output, Report[] reports) {
            string directory = Path.GetDirectoryName(output)!;
            StringBuilder markdown = new();
            markdown.AppendLine("# 整数乗算ベンチマーク結果");
            markdown.AppendLine();
            markdown.AppendLine("このファイルは `AvxUIntMulBenchmarks --report` で生成されます。速度比は同じ CSV 内の計測型・入力・ジョブ・カテゴリに属する基準実装の中央値 ÷ 対象の中央値です。太字は基準実装、ダッシュは値を取得できなかった項目です。");
            markdown.AppendLine();
            markdown.AppendLine("## 概要");
            markdown.AppendLine();
            markdown.AppendLine($"{reports.Length} 件の CSV に {reports.Sum(report => report.Rows.Length):#,0} 行の測定結果があります。");
            markdown.AppendLine();
            markdown.AppendLine("| 測定セット | レポート | 行数 | 最大速度比 | 対象 |");
            markdown.AppendLine("| --- | --- | ---: | ---: | --- |");
            foreach (Report report in reports) {
                Result? fastest = report.Rows.Where(row => !row.Measurement.Baseline && row.Speedup.HasValue)
                    .OrderByDescending(row => row.Speedup).FirstOrDefault();
                string target = fastest is null ? "—" :
                    Cell($"{fastest.Measurement.Type} {fastest.Measurement.Input} {fastest.Measurement.Method}");
                markdown.AppendLine($"| {Cell(report.Run)} | {CsvLink(directory, report.Path)} | {report.Rows.Length} | {Speedup(fastest?.Speedup)} | {target} |");
            }

            foreach (var run in reports.GroupBy(report => report.Run)) {
                markdown.AppendLine();
                markdown.AppendLine($"## {Cell(run.Key)}");
                foreach (Report report in run) {
                    markdown.AppendLine();
                    markdown.AppendLine($"### {Cell(Path.GetFileName(report.Path))}");
                    markdown.AppendLine();
                    markdown.AppendLine(CsvLink(directory, report.Path));
                    markdown.AppendLine();
                    markdown.AppendLine("| 計測型 | 入力 | ジョブ・環境 | カテゴリ | 実装 | 平均 (ns/op) | 中央値 (ns/op) | 標準偏差 (ns/op) | 割り当て/op | 速度比 |");
                    markdown.AppendLine("| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |");
                    foreach (Result row in report.Rows) {
                        Measurement m = row.Measurement;
                        string job = Cell($"{m.Job} {m.Runtime}");
                        string method = m.Baseline ? $"**{Cell(m.Method)}**" : Cell(m.Method);
                        markdown.AppendLine($"| {Cell(m.Type)} | {Cell(m.Input)} | {job} | {Cell(m.Category)} | {method} | {Time(m.Mean)} | {Time(m.Median)} | {Time(m.StdDev)} | {Cell(m.Allocated)} | {Speedup(row.Speedup)} |");
                    }
                }
            }

            Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, $".{Path.GetFileName(output)}.{Guid.NewGuid():N}.tmp");
            try {
                File.WriteAllText(temporary, markdown.ToString());
                File.Move(temporary, output, overwrite: true);
            }
            finally {
                File.Delete(temporary);
            }
        }

        private static string Cell(string value) {
            if (string.IsNullOrWhiteSpace(value)) {
                return "—";
            }
            return value.Trim().Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                .Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ");
        }

        private static string CsvLink(string directory, string path) {
            string relativePath = Path.GetRelativePath(directory, path);
            string escapedPath = Path.IsPathRooted(relativePath) ? new Uri(path).AbsoluteUri :
                string.Join("/", relativePath.Split(Path.DirectorySeparatorChar).Select(Uri.EscapeDataString));
            return $"[{Cell(Path.GetFileName(path))}]({escapedPath})";
        }

        private static string Time(double? value) => value?.ToString("#,0.###", CultureInfo.InvariantCulture) ?? "—";

        private static string Speedup(double? value) =>
            value is double ratio ? ratio.ToString("0.00", CultureInfo.InvariantCulture) + "×" : "—";

        private sealed record MethodDefinition(string Categories, bool Baseline);
        private sealed record BenchmarkDefinition(Dictionary<string, MethodDefinition> Methods, string[] Parameters);
        private sealed record Measurement(string Type, string Input, string Job, string Runtime, string Category,
            string Method, bool Baseline, double? Mean, double? Median, double? StdDev, string Allocated);
        private sealed record Result(Measurement Measurement, double? Speedup);
        private sealed record Report(string Path, string Run, Result[] Rows);
    }
}
