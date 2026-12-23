using Syncfusion.Compression.Zip;

//Initialize ZipArchive.
ZipArchive zipArchive = new ZipArchive();
//Add a file to the archive.
zipArchive.AddFile("Template1.txt");
//Save and close the archive.
zipArchive.Save("Output.zip");
zipArchive.Close();
