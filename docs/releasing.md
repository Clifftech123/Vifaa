# Releasing Vifaa

The version comes from the git tag, through MinVer. Nothing in the project files needs a version bump.

| When | What is published |
| --- | --- |
| A merge into `develop` | Nothing. The pull request was already built and tested |
| A merge into `main` | Preview packages, to GitHub Packages |
| A version tag, such as `v2.0.0` | The release, to NuGet.org |

## Publish a release

1. Check that the build is green on `main`.
2. In `CHANGELOG.md`, move the **Unreleased** notes under the new version, and merge that change.
3. Tag the commit and push the tag:

   ```sh
   git tag v2.0.0
   git push origin v2.0.0
   ```

The Release workflow then builds, tests, publishes the packages to NuGet.org and creates the GitHub release. A tag such as `v2.0.0-preview.1` publishes a prerelease.

Publishing needs a `NUGET_API_KEY` repository secret that is allowed to push packages matching `Vifaa.*`.

A version on NuGet.org cannot be replaced or deleted, only unlisted. Try a preview tag first.
