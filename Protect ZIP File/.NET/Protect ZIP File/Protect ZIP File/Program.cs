using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.AddFile("Template1.txt");
zipArchive.Protect("password", EncryptionAlgorithm.AES256);
zipArchive.Save("Protected.zip");
zipArchive.Close();
