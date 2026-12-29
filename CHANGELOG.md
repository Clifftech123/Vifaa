# Changelog

Notable changes to Vifaa. Versions follow [Semantic Versioning](https://semver.org).

## Unreleased

### Changed

- Renamed the project from AzureStorage.Standard to Vifaa, with new package names and namespaces. See the [migration guide](docs/migration.md).
- Moved each Azure service into its own package under `src/`.
- Moved contracts and models out of Core and into the package that owns them. Core types now live in the `Vifaa` namespace.
- Missing names are rejected the same way by every client.
- New logo, brand colours and documentation.

### Added

- `AddVifaa()` with `AddBlobs()`, `AddQueues()`, `AddTables()` and `AddFiles()` for dependency injection.
- `FromClient(...)` on every client, to wrap an Azure SDK client you configured yourself.
- `VifaaOptions`, one place for the shared retry and storage settings.
- .NET 10 and .NET 11 support.

### Removed

- The `AzureBlobClient` SAS overloads that took the Azure SDK permissions type.
- `AzureStorageFactory` and `IStorageFactory`, replaced by `AddVifaa(options => ...)`, which configures every storage client in one place.

## 1.0.0

Released in October 2025 as AzureStorage.Standard.
