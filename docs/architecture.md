# Vifaa v2 architecture

## Decision 01 · One package per Azure service

A consumer references only the adapters it uses. Each adapter depends on Vifaa.Core and its official Azure SDK. There is no dependency from Core to a concrete Azure service or between sibling adapters. Dactro remains independent.

## Decision 02 · Folder structure

Every service package has the same shape:

| Place | Holds |
| --- | --- |
| Package root | What users call: the client interface and the client |
| `Configuration/` | How the package is set up: the `Add...()` method and any options |
| `Models/` | The data users pass in and get back |
| `Internal/` | Helpers users never see |

A large client is split by feature into files such as `BlobStorageClient.Uploads.cs`. Its interface stays in one file, so the whole API can be read in one place. Namespaces follow features, not kinds of file. Setup code and shared errors sit in folders but use the `Vifaa` namespace, so an application needs only `using Vifaa;`.

**Vifaa.Core** has `Configuration/` for `VifaaOptions` (the retry and storage settings) and `AddVifaa()`, and `Errors/` for the shared exception. Settings used by several packages belong in Core. Settings for one service belong in that service's own `Configuration/` folder.

**src/Shared** holds internal code compiled into the packages through `Directory.Build.targets`. It is never published. `Guard.cs` goes into every package. `Storage/` goes only into packages that set `IsVifaaStorageLibrary`. Add code here when at least two packages need it.

Each package has its own test project, `tests/Vifaa.X.Tests`, with `Unit/` and `Integration/` folders.

## Decision 03 · One job per class

- A **client** validates its input, calls Azure and reports errors. Nothing else.
- A **mapper** turns Azure SDK types into Vifaa models, or back.
- A **validator** checks input that needs more than `Guard`.
- **Vifaa.Core** holds only types that every storage package shares. Contracts and models belong to their own package.

The Azure SDK owns retries. Do not add a second retry layer.

## Decision 04 · Adding another service

Start with one use case, its official SDK client and an integration test. Keep SDK-specific policies in the adapter. Provide an application-owned SDK client path and use the shared registration helper. Verify the new package restores in a clean consumer without other modules. Add its README, migration notes and CI checks before release.

## Decision 05 · Build and release

Directory.Build.props at the root controls library builds and packaging. Directory.Packages.props pins dependencies. New package directories and project filenames match under src. Samples and tests cannot be packed. No credentials belong in project files or logs.
