# Vifaa v2 architecture

## Decision 01 · One package per Azure service

An application installs only the packages it uses. Each one depends on Vifaa.Core and the official Azure SDK of its service. Core depends on no Azure service, and the packages never depend on each other.

**Vifaa.Identity** is the one package without a client. It sets up the sign-in that the clients of the other packages use.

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

**src/Shared** holds internal code compiled into the packages through `Directory.Build.targets`. It is never published. `Guard.cs` goes into every package. `Clients/` goes into every service package and registers its client, with the credential that Vifaa.Identity sets up under a fixed key. `Storage/` goes only into packages that set `IsVifaaStorageLibrary`. Add code here when at least two packages need it.

Each package has its own test project, `tests/Vifaa.X.Tests`, with a `Unit/` folder. Blobs, Queues and Tables also have an `Integration/` folder, because the Azurite emulator supports them.

## Decision 03 · One job per class

- A **client** validates its input, calls Azure and reports errors. Nothing else.
- A **mapper** turns Azure SDK types into Vifaa models, or back.
- **Vifaa.Core** holds only types that several packages share. Contracts and models belong to their own package.

The Azure SDK owns retries. Do not add a second retry layer.

## Decision 04 · Adding another service

1. Start with one use case and the official SDK client of the service.
2. Follow the folder structure above, and register the client with the helpers in `src/Shared`. Pass on the credential they give you, so that Vifaa.Identity works.
3. Let an application bring its own SDK client, through `FromClient(...)` and the `Add...()` method.
4. Test success, cancellation, failures and a failed sign-in. Add integration tests if an emulator supports the service.
5. Install the packed package in an empty application, to check that it needs nothing else.
6. Add its README, its guide in `docs/`, a row in the main README and a line in the changelog.

## Decision 05 · Map the whole service

Each package covers everything its Azure SDK can do from an application, so nobody has to install the SDK package beside it. Only deployment tasks, such as creating accounts, are left to Azure Resource Manager. Every guide ends with a **Not covered** table that says what is left out and why.

- **One client per job.** When a service has two audiences, each gets its own interface and `Add...()` method, with its own rights: for example `IServiceBusMessagingClient` and `IServiceBusManagementClient`, or `IKeyVaultSecretClient`, `IKeyVaultKeyClient` and `IKeyVaultCertificateClient`. An application registers only what it uses.
- **Small inputs get Vifaa types; large settings use the SDK's.** Service properties, access policies, HTTP headers, queue and container settings, certificate policies and the like have dozens of options that change with the service. Copying them would fall behind, so they are the Azure SDK types. Vifaa never gives one of its own types the name of an SDK type.
- **Writes that can be repeated are retried; others are not.** Sending a push notification or starting a job is never retried, so a lost answer cannot deliver twice.

## Decision 06 · Build and release

`Directory.Build.props` at the root controls how the libraries are built and packed. `Directory.Packages.props` holds the version of every dependency. A package folder and its project file have the same name. Samples and tests cannot be packed. No credentials belong in project files or logs.
