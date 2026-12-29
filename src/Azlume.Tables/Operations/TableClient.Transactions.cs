using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Azlume.Core;
using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using AzureTableEntity = Azure.Data.Tables.TableEntity;
using CustomITableEntity = Azlume.Core.Domain.Models.ITableEntity;

namespace Azlume.Tables;

public partial class TableClient {
    /// <summary>
    /// Executes multiple operations as a batch transaction.
    /// <para>
    /// All operations in a batch must operate on entities with the same partition key.
    /// The batch is atomic - either all operations succeed or all fail.
    /// Maximum of 100 operations per batch.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/performing-entity-group-transactions">Performing Entity Group Transactions</see>
    /// </para>
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="actions">The collection of batch actions to execute.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="actions"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., mixed partition keys, too many operations).</exception>
    public async Task ExecuteBatchAsync(string tableName, IEnumerable<Azlume.Core.Domain.Models.TableTransactionAction> actions, CancellationToken cancellationToken = default) {
        ValidateTableName(tableName);

        if (actions == null || !actions.Any())
            throw new ArgumentException("Batch actions cannot be null or empty.", nameof(actions));

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var batchActions = new List<Azure.Data.Tables.TableTransactionAction>();

            foreach (var action in actions) {
                var tableEntity = ConvertToTableEntity(action.Entity);

                switch (action.ActionType) {
                    case Azlume.Core.Domain.Models.TableTransactionActionType.Insert:
                        batchActions.Add(new Azure.Data.Tables.TableTransactionAction(Azure.Data.Tables.TableTransactionActionType.Add, tableEntity));
                        break;
                    case Azlume.Core.Domain.Models.TableTransactionActionType.Update:
                        batchActions.Add(new Azure.Data.Tables.TableTransactionAction(Azure.Data.Tables.TableTransactionActionType.UpdateMerge, tableEntity, new ETag(action.ETag)));
                        break;
                    case Azlume.Core.Domain.Models.TableTransactionActionType.Upsert:
                        batchActions.Add(new Azure.Data.Tables.TableTransactionAction(Azure.Data.Tables.TableTransactionActionType.UpsertReplace, tableEntity));
                        break;
                    case Azlume.Core.Domain.Models.TableTransactionActionType.Delete:
                        batchActions.Add(new Azure.Data.Tables.TableTransactionAction(Azure.Data.Tables.TableTransactionActionType.Delete, tableEntity, new ETag(action.ETag)));
                        break;
                }
            }

            await tableClient.SubmitTransactionAsync(batchActions, cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to execute batch transaction on table '{tableName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
