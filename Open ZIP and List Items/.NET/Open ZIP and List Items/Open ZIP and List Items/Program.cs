using System;
using System.Text.RegularExpressions;
using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.Open("Input.zip");
foreach (ZipArchiveItem item in zipArchive.Items)
    Console.WriteLine($"{item.ItemName}: {item.OriginalSize} -> {item.CompressedSize} bytes");

int byName = zipArchive.Find("Template1.txt");
int byPattern = zipArchive.Find(new Regex(@"\.txt$"));
Console.WriteLine($"{byName}, {byPattern}");
zipArchive.Close();
