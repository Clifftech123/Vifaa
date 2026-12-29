
using Azlume.Queues;
using Azlume.Blobs;
using Azlume.Files;

namespace Azlume.Core.Domain.Abstractions {
    /// <summary>Constructs configured clients for the selected Azure services.</summary>
    public interface IStorageFactory {
        /// <summary>
        /// Creates a Blob Storage client
        /// </summary>
        IBlobClient CreateBlobClient();

        /// <summary>
        /// Creates a Queue Storage client
        /// </summary>
        IQueueClient CreateQueueClient();

        /// <summary>
        /// Creates a Table Storage client
        /// </summary>
        ITableClient CreateTableClient();

        /// <summary>
        /// Creates a File Share Storage client
        /// </summary>
        IFileShareClient CreateFileShareClient();
    }
}