using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Syncfusion.Compression.Zip;

ZipArchive zipArchive = new ZipArchive();
zipArchive.Open("Input.zip");

//Replace the content of an item.
zipArchive.UpdateItem("Template1.txt", Encoding.UTF8.GetBytes("Updated"));
//Remove one item by name.
zipArchive.RemoveItem("Template2.txt");
//Remove all items that match a pattern.
zipArchive.Remove(new Regex(@"\.log$"));
//Add a new item.
MemoryStream data = new MemoryStream(Encoding.UTF8.GetBytes("New item"));
zipArchive.AddItem("Notes.txt", data, true, Syncfusion.Compression.FileAttributes.Normal);

zipArchive.Save("Output.zip");
zipArchive.Close();
