using System.IO;
using Syncfusion.Compression.Zip;

string root = Path.GetFullPath("Input");
ZipArchive zipArchive = new ZipArchive();
foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
{
    string name = file.Substring(root.Length + 1).Replace('\\', '/');
    zipArchive.AddItem(name, File.OpenRead(file), true, Syncfusion.Compression.FileAttributes.Normal);
}
zipArchive.Save("Output.zip");
zipArchive.Close();
