using Buildalyzer;

// Analyze the source project with Buildalyzer — same as Stryker does internally
var projectPath = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
        "src", "StrykerX64Repro", "StrykerX64Repro.csproj"));

Console.WriteLine($"Project path: {projectPath}");
Console.WriteLine();

var manager = new AnalyzerManager();
var analyzer = manager.GetProject(projectPath);
var results = analyzer.Build();

foreach (var result in results)
{
    var targetDir = result.GetProperty("TargetDir");
    var targetFileName = result.GetProperty("TargetFileName");
    var targetPath = result.GetProperty("TargetPath");
    var outputPath = result.GetProperty("OutputPath");
    var platform = result.GetProperty("PlatformTarget");
    var rid = result.GetProperty("RuntimeIdentifier");

    Console.WriteLine($"TargetFramework : {result.TargetFramework}");
    Console.WriteLine($"PlatformTarget  : {platform}");
    Console.WriteLine($"RuntimeIdentifier: {rid}");
    Console.WriteLine($"OutputPath      : {outputPath}");
    Console.WriteLine($"TargetDir       : {targetDir}");
    Console.WriteLine($"TargetFileName  : {targetFileName}");
    Console.WriteLine($"TargetPath      : {targetPath}");
    Console.WriteLine();

    var assemblyPath = Path.Combine(targetDir ?? "", targetFileName ?? "");
    Console.WriteLine($"Buildalyzer assembly path: {assemblyPath}");
    Console.WriteLine($"File exists?             : {File.Exists(assemblyPath)}");

    // Also check what Stryker would construct
    Console.WriteLine();
    Console.WriteLine($"[!] If 'File exists?' is false, this reproduces the Stryker x64 issue:");
    Console.WriteLine($"    Stryker expects DLL at: {assemblyPath}");
    Console.WriteLine($"    But the actual DLL may be at a different path.");
}
