namespace Vifaa.DataLake.Internal;

/// <summary>Turns the answer to an upload into a <see cref="DataLakeUploadResult"/>.</summary>
internal static class DataLakeUploadResultMapper {
    /// <summary>Maps the answer to the last request of an upload.</summary>
    internal static DataLakeUploadResult ToDataLakeUploadResult(PathInfo info) => new DataLakeUploadResult {
        ETag = info.ETag.ToString(),
        LastModified = info.LastModified
    };
}
