using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.Open("Protected.zip", "password");
zipArchive.UnProtect();
zipArchive.Save("Unprotected.zip");
zipArchive.Close();
