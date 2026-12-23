using Syncfusion.Compression.Zip;

ZipArchive target = new ZipArchive();
target.Open("First.zip");
ZipArchive source = new ZipArchive();
source.Open("Second.zip");
foreach (ZipArchiveItem item in source.Items)
{
    //Skip names that already exist.
    if (target.Find(item.ItemName) < 0)
        target.AddItem(item.Clone());
}
target.Save("Merged.zip");
target.Close();
source.Close();
