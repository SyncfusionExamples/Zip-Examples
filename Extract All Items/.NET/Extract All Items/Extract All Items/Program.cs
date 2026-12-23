using System;
using System.IO;
using Syncfusion.Compression.Zip;

string root = Path.GetFullPath("Extracted") + Path.DirectorySeparatorChar;
ZipArchive zipArchive = new ZipArchive();
zipArchive.Open("Input.zip");
foreach (ZipArchiveItem item in zipArchive.Items)
{
    string target = Path.GetFullPath(Path.Combine(root, item.ItemName));
    if (!target.StartsWith(root, StringComparison.Ordinal))
        throw new IOException("Unsafe item name: " + item.ItemName);

    if (item.ItemName.EndsWith("/") || item.DataStream == null)
    {
        Directory.CreateDirectory(target);
        continue;
    }
    Directory.CreateDirectory(Path.GetDirectoryName(target));
    item.DataStream.Position = 0;
    using (FileStream file = File.Create(target))
        item.DataStream.CopyTo(file);
}
zipArchive.Close();
