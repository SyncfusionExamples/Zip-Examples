using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.AddFile("Template1.txt", "password1");
zipArchive.AddFile("Template2.txt", "password2");
zipArchive.Save("PerItem.zip");
zipArchive.Close();
