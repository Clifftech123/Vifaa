# Contributing to Vifaa

Thanks for helping. Bug fixes, documentation corrections and new use cases are all welcome.

## Build and test

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), plus the .NET 10 runtime because the tests run on both versions. Integration tests also need Node.js, to run the Azurite emulator.

```sh
dotnet build Vifaa.sln -c Release
dotnet test Vifaa.sln -c Release --no-build --filter Category=Unit
```

For the integration tests, start Azurite in a second terminal:

```sh
npx --yes azurite@3.35.0 --silent --inMemoryPersistence --skipApiVersionCheck --disableTelemetry
dotnet test Vifaa.sln -c Release --no-build --filter Category=Integration
```

They create and delete test data, so use a disposable emulator.

## Make a change

1. For anything larger than a small fix, [open an issue](https://github.com/Clifftech123/Vifaa/issues) first so we can agree on the approach.
2. Read [the architecture notes](docs/architecture.md).
3. Add a test that fails without your change.
4. Add a line under **Unreleased** in [CHANGELOG.md](CHANGELOG.md).
5. Open a pull request.

## Add an Azure service

Start with one use case. Describe the Azure SDK operation, the repeated work Vifaa would remove, and how contributors can test it safely. The [roadmap](README.md#roadmap) lists the services we plan to add.

## Report a bug

Include the package, its version, your .NET version and the smallest code that shows the problem. Remove keys, connection strings and SAS URLs first. Security problems go through [SECURITY.md](SECURITY.md).
