using System.IO.Compression;

string nexusUrl = "http://localhost:8081";
string repository = "test-nuget";
string packageId = "HelloWorld";
string version = "1.0.0";

string packageFile = $"{packageId}.{version}.nupkg";

string downloadUrl =
    $"{nexusUrl}/repository/{repository}/" +
    $"v3/content/{packageId.ToLowerInvariant()}/" +
    $"{version}/{packageFile.ToLowerInvariant()}";

string downloadFolder = "packages";
string outputFolder = "lib";

Directory.CreateDirectory(downloadFolder);
Directory.CreateDirectory(outputFolder);

string packagePath =
    Path.Combine(downloadFolder, packageFile);

Console.WriteLine("Downloading package from Nexus...");
Console.WriteLine(downloadUrl);

using HttpClient client = new HttpClient();

try
{
    // Download the NuGet package
    byte[] packageData =
        await client.GetByteArrayAsync(downloadUrl);

    await File.WriteAllBytesAsync(packagePath, packageData);

    Console.WriteLine("Package downloaded successfully!");

    // Extract the NuGet package
    string extractFolder =
        Path.Combine(downloadFolder, "extracted");

    if (Directory.Exists(extractFolder))
        Directory.Delete(extractFolder, true);

    ZipFile.ExtractToDirectory(packagePath, extractFolder);

    Console.WriteLine("Package extracted successfully!");

    // Find the DLL
    string[] dllFiles =
        Directory.GetFiles(
            extractFolder,
            "*.dll",
            SearchOption.AllDirectories);

    if (dllFiles.Length == 0)
    {
        Console.WriteLine("No DLL files found in package.");
        return;
    }

    // Copy DLLs into the lib folder
    foreach (string dll in dllFiles)
    {
        string destination =
            Path.Combine(outputFolder, Path.GetFileName(dll));

        File.Copy(dll, destination, true);

        Console.WriteLine($"DLL copied: {destination}");
    }

    Console.WriteLine("Download process completed!");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"HTTP error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
