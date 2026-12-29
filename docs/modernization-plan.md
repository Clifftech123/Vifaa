# AzureStorage.Standard • Code review and modernization plan

> This is a historical review, written before the project was renamed to Vifaa. File paths and names below refer to the old layout.

26 December 2026 · Isaiah Clifford Opoku · Proposal for discussion

**First release goal:** make a create-only upload safe, prove it in CI, and give a new user a working five-minute example. Keep the four service packages independently installable. Reserve incompatible API changes for a major release.

## Review baseline

Reviewed main at `e057c45`. The tracked trees of main and origin/develop were identical. Since tag v1.0.0 only two workflows and Directory.Packages.props changed. This review covers the existing implementation, including defects that predate those commits. No separate rewrite was identified on either branch.

The solution already has useful boundaries. Blobs, Files, Tables and Queues depend on Core, dependency versions are centralized, and the repository includes XML documentation, MinVer and integration fixtures. Retain those investments. The biggest gap is that the examples and tests can appear healthy while the real adapters behave differently.

## Findings in priority order

### 1. High — create-only Blob uploads can replace data

[AzureBlobClient.cs, lines 823–847](../AzureStorage.Standard.Blobs/AzureBlobClient.cs#L823-L847) creates upload options with optional headers. The request never receives the overwrite flag. Only the exception handler checks it. Microsoft documents that the [options overload](https://learn.microsoft.com/en-us/dotnet/api/azure.storage.blobs.blobclient.uploadasync) replaces existing content unless conditions prevent it. This affects callers of the byte, path and bulk helpers too.

- **Fix** — apply a server-side create-only condition (If-None-Match with wildcard) when overwrite is false. Keep content type and propagate the service status and code. Avoid a separate existence check.
- **Proof** — upload A with metadata, attempt B with overwrite disabled, verify a conflict and unchanged bytes and metadata. Repeat with overwrite enabled. Race two create-only writers against one fresh name and require exactly one success. Run against Azurite and confirm service behavior before release.

### 2. High — CI can pass without executing unit tests

[Workflow line 56](../.github/workflows/ci-cd.yml#L56) filters on Category=Unit. That filter selected **zero** tests locally. Selecting UnitTests by fully qualified name ran **68**. Additionally, [the first Blob test](../AzureStorage.Standard.Tests/UnitTests/BlobClientUnitTests.cs#L14-L45) configures and invokes the same mocked interface. It cannot catch finding 1.

- Apply consistent class-level traits or separate unit and integration projects. Fail either required job when its TRX executed count is zero. Publish counts in the job summary.
- Instantiate the real wrapper around an injected SDK client or test transport. Assert request conditions, cancellation and result mapping. Follow [Microsoft’s Azure SDK testing guidance](https://learn.microsoft.com/en-us/dotnet/azure/sdk/unit-testing-mocking).
- Pin Azurite and replace the fixed five-second sleep with a bounded readiness check. Use isolated names and deterministic cleanup. Keep live Azure Files checks in a separate opt-in environment.

### 3. High — the documented identity path cannot work as shown

[README.MD, lines 147–154](../README.MD#L147-L154) suggests a service URI enables managed identity. [StorageOptions.Validate](../AzureStorage.Standard.Core/Domain/Models/StorageOptions.cs#L58-L66) requires account authentication without a connection string. Even past validation, [the Blob constructor](../AzureStorage.Standard.Blobs/AzureBlobClient.cs#L37-L51) passes only a URI. The account branch constructs a shared key even though the validator accepts a SAS token.

Remove the unsupported example now. Prefer an overload accepting an already configured Azure SDK client so the host controls credential selection. Test connection string, shared key, SAS, token credential and invalid combinations independently for each service. Document only verified combinations. Never print SAS query strings, keys or connection strings.

### 4. High — file replacement and partial writes

[FileShareClient.cs, lines 399–410](../AzureStorage.Standard.Files/FileShareClient.cs#L399-L410) separates existence checking, creation and transfer. Another writer can intervene. A transfer failure after creation can leave an incomplete destination. Reading Length also excludes some streams. [Local Blob downloads](../AzureStorage.Standard.Blobs/AzureBlobClient.cs#L338-L346) similarly check a path before opening it.

Define create-only and replace semantics separately. Verify which Azure Files operations can enforce them atomically. Reject unsupported guarantees explicitly. For local downloads, stage in the destination directory and commit with the requested replacement policy. Test competing writers, interrupted transfers, non-seekable streams and cleanup without deleting another writer’s file.

### 5. Medium — retries, cancellation and diagnostics

[Blob retry helper](../AzureStorage.Standard.Blobs/Internal/RetryPolicyHelper.cs#L28-L41) and [Files retry helper](../AzureStorage.Standard.Files/Internal/RetryPolicyHelper.cs#L28-L41) add Polly retries and print exception messages. Their execution calls omit the cancellation token for backoff. [Bulk Blob upload](../AzureStorage.Standard.Blobs/AzureBlobClient.cs#L918-L940) catches all exceptions, wrapping cancellation and including successful names in the message.

Prefer one retry owner per operation. Start with [SDK retry configuration](https://learn.microsoft.com/en-us/azure/storage/blobs/storage-retry-policy). Retain outer retries only for tested replay-safe operations. Test actual request counts, cancellation during delay and stream position on retry. Preserve cancellation as cancellation. Use opt-in structured diagnostics with safe status fields. Return per-item outcomes in a future bulk API.

### 6. Medium — package discovery and examples

- [Root quick start](../README.MD#L51-L69) imports the wrong namespace for StorageOptions and passes path strings to methods intended for other shapes. Use the actual Domain.Models namespace, UploadBlobFromFileAsync and DownloadBlobToFileAsync. Compile the example in CI.
- [The sample](../AzureStorage.Standard.Sample/Program.cs) serves weather forecasts. Replace it with a minimal storage round trip. Leave deployment and credentials outside the sample.
- The README advertises .NET Standard 2.0 and .NET 7. [The project](../AzureStorage.Standard.Blobs/AzureStorage.Standard.Blobs.csproj#L5) targets netstandard2.1, net8.0 and net9.0. List actual assets separately from runtime compatibility. Explain that Core is the fifth, transitive package.
- Fix AzureStroage in repository URLs, test project and workflow paths together. Treat the public [AzureSt.Storage.Standard.Queues namespace](../AzureStorage.Standard.Core/Domain/Abstractions/IQueueClient.cs#L7) as a compatibility issue. A spelling correction can break existing imports.

## Proposed project layout

Move files only after the current packages have regression coverage. Keep the package IDs stable. Use shared build properties for repository metadata, Source Link, versioning and common compiler settings. Keep service-specific descriptions and dependencies in each project.

```text
src/
  AzureStorage.Standard.Core/       Shared options, contracts and error types
  AzureStorage.Standard.Blobs/      Blob operations and request conditions
  AzureStorage.Standard.Files/      Share, directory and file operations
  AzureStorage.Standard.Queues/     Message encoding and receipt handling
  AzureStorage.Standard.Tables/     Entity conversion and concurrency
tests/
  Unit/                            Real wrappers with controlled SDK responses
  Integration/                     Azurite and separate live Files fixtures
  PackageSmoke/                    Consumer builds from a local NuGet feed
samples/
  Quickstart/                      Runnable example used by the README
docs/
  authentication.md
  compatibility.md
  migration.md
```

Keep Core independent of the concrete packages. The [current factory](../AzureStorage.Standard.Core/Application/AzureStorageFactory.cs#L39-L71) accepts optional delegates and fails at creation time when one is missing. Prefer direct service construction for single-package users. Preserve the factory for existing callers and evaluate optional registration helpers only if consumers need them.

For Queues, demonstrate how [byte input becomes Base64 text](../AzureStorage.Standard.Queues/QueueClient.cs#L271) and test receipt rotation after updates. For Tables, specify which properties [reflection maps](../AzureStorage.Standard.Tables/TableClient.cs#L512-L539), test ignored and unsupported properties, and verify ETag conflicts and merge versus replace. Avoid a common CRUD layer that hides those differences.

## A new first impression

Suggested README opening

> **AzureStorage.Standard**
> Work with Azure Blobs, Files, Queues and Tables from .NET. Install the service package you need and try a local storage round trip.

1. Put a verified build badge, license and package links below the title. Show one installation command and one tested example before the full feature list.
2. Show the expected result and cleanup. Explain why a developer would choose the wrapper and when the underlying SDK gives more control.
3. Give each service a consistent NuGet page with one task, supported authentication modes, failure behavior and a link to the runnable example. Use an original package icon with a shared visual style.
4. Add CONTRIBUTING.md, SECURITY.md with a working private contact, CHANGELOG.md and a migration guide. Ask contributors to redact diagnostics. Link real release notes instead of repeating static feature claims.

## Delivery sequence and acceptance criteria

| Change | Ready when |
| --- | --- |
| 1. Restore confidence | Both CI test groups execute. A regression test fails against the old create-only implementation. |
| 2. Protect data | Blob, Files and local destination tests cover collisions and interruption. No unsupported safety guarantee remains in docs. |
| 3. Repair onboarding | A clean consumer restores the five local packages, builds the published snippets and runs the quick start. Authentication claims match tests. |
| 4. Consolidate internals | Retry counts are bounded. Cancellation works. No raw exception text is written to stdout. Queue and Table contracts have regression tests. |
| 5. Refresh packaging | Inspect packed metadata, dependency graph, license, README, symbols and URLs. Compare public APIs against the last published artifacts before publishing. |
| 6. Consider a major version | Publish a preview and migration table for any renamed types, changed defaults or removed targets. Keep compatible repairs on the existing line. |

Follow [Microsoft’s library compatibility guidance](https://learn.microsoft.com/en-us/dotnet/standard/library-guidance/breaking-changes). Choose target frameworks from consumer requirements and the supported runtime matrix. Do not drop a target solely to simplify the directory move.

## Local verification

Release build passed with zero errors and warnings. The machine had .NET 10 and 11 runtimes. The net9.0 test host used major-version roll-forward for this review. Repeat on the intended runtime in CI.

```sh
dotnet build AzureStorage.Standard.sln -c Release
project=AzureStorage.Standard.Tests/AzureStroage.Standard.Tests.csproj
DOTNET_ROLL_FORWARD=Major dotnet test "$project" -c Release --no-build --filter Category=Unit
DOTNET_ROLL_FORWARD=Major dotnet test "$project" -c Release --no-build --filter 'FullyQualifiedName~UnitTests'
```

Azurite was unavailable. No live Azure resources, credentials or package publishing were used. The storage findings are source-review results, not reproduced production incidents. This document proposes changes. It does not implement them.
