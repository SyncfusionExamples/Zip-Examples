using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.AddFile("Template1.txt");
zipArchive.AddFile("Template2.txt");
zipArchive.Save("Output.zip");
zipArchive.Close();
