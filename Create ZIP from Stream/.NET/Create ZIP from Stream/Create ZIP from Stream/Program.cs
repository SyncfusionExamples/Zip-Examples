using System.IO;
using System.Text;
using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
MemoryStream data = new MemoryStream(Encoding.UTF8.GetBytes("Hello World"));
zipArchive.AddItem("Reports/Summary.txt", data, true, Syncfusion.Compression.FileAttributes.Normal);

//Save to a stream. The second argument keeps the output stream open when false.
MemoryStream output = new MemoryStream();
zipArchive.Save(output, false);
zipArchive.Close();
output.Position = 0;
