using System;
using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.OnZipArchiveItemPasswordNeeded += (sender, args) =>
{
    args.Password = args.FileName == "Template1.txt" ? "password1" : "password2";
};
zipArchive.Open("PerItem.zip");
foreach (ZipArchiveItem item in zipArchive.Items)
    Console.WriteLine($"{item.ItemName}: {item.DataStream.Length} bytes");
zipArchive.Close();
