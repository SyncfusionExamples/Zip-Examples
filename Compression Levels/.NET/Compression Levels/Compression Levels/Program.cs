using System.IO;
using Syncfusion.Compression;

byte[] data = File.ReadAllBytes("Template1.txt");
MemoryStream compressed = new MemoryStream();
//Pass the compression level to the writer.
CompressedStreamWriter writer = new CompressedStreamWriter(compressed, false, CompressionLevel.Best, false);
writer.Write(data, 0, data.Length, true);
writer.Close();
