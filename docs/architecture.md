# Azlume v2 architecture

## Decision 01 · One package per Azure service

A consumer references only the adapters it uses. Each adapter depends on Azlume.Core and its official Azure SDK. There is no dependency from Core to a concrete Azure service or between sibling adapters. Dactro remains independent.

## Decision 02 · Group by responsibility

- Core holds the builder and DI conventions, shared storage configuration, retry settings and error type. Only move something here if more than one module needs it.
- Each module owns Contracts, Models, Operations, registration and client construction. Operations are grouped by behavior. The public client is a small façade. Partial declarations keep each behavior beside its related overloads without adding a layer per method.
- Code that has a separate responsibility, such as entity mapping, gets its own file. Extract standalone collaborators when they need independent dependencies or tests.
- Tests mirror services and operation groups. Unit tests check contracts and registration without a network. Azurite covers Blob, Queue and Table behavior. Azure Files requires separate service validation.

## Decision 03 · Adding another service

Start with one use case, its official SDK client and an integration test. Keep SDK-specific policies in the adapter. Provide an application-owned SDK client path and use the shared registration helper. Verify the new package restores in a clean consumer without other modules. Add its README, migration notes and CI checks before release.

## Decision 04 · Build and release

Directory.Build.props at the root controls library builds and packaging. Directory.Packages.props pins dependencies. New package directories and project filenames match under src. Samples and tests cannot be packed. No credentials belong in project files or logs.
