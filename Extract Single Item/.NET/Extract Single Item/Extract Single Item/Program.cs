using System.IO;
using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.Open("Input.zip");
ZipArchiveItem item = zipArchive["Template1.txt"];
item.DataStream.Position = 0;
using (FileStream file = File.Create("Extracted.txt"))
    item.DataStream.CopyTo(file);
zipArchive.Close();
