# Vifaa tests

Each package has its own test project with a `Unit/` folder. Blobs, Queues and Tables also have an `Integration/` folder.

```sh
# Everything that runs without a network
dotnet test Vifaa.sln --filter Category=Unit

# One package
dotnet test tests/Vifaa.Blobs.Tests
```

Integration tests need the Azurite emulator, running in a second terminal:

```sh
npx --yes azurite@3.35.0 --silent --inMemoryPersistence --skipApiVersionCheck --disableTelemetry
dotnet test Vifaa.sln --filter Category=Integration
```

Azurite does not support Azure Files or Data Lake Storage, so Vifaa.Files and Vifaa.DataLake have unit tests only, like the packages for services other than storage.

When you add a package, add its test project next to these. `Directory.Build.props` in this folder supplies the test packages.
