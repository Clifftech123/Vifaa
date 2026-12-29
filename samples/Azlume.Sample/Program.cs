using Azlume.Blobs;
using Azlume.Core.Domain.Models;

using var blobs = new AzureBlobClient(new StorageOptions { ConnectionString = "UseDevelopmentStorage=true" });
var container = $"azlume-{Guid.NewGuid():N}";
await blobs.CreateContainerIfNotExistsAsync(container);
try {
    const string key = "hello.txt";
    var bytes = "Hello from Azlume"u8.ToArray();
    await blobs.UploadBlobAsync(container, key, bytes, overwrite: false);
    var downloaded = await blobs.DownloadBlobAsBytesAsync(container, key);
    if (!bytes.SequenceEqual(downloaded)) throw new IOException("Round trip mismatch.");
    Console.WriteLine(System.Text.Encoding.UTF8.GetString(downloaded));
}
finally {
    await blobs.DeleteContainerAsync(container);
}
