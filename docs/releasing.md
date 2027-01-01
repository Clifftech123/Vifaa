# Releasing Vifaa

The version comes from the git tag, through MinVer. Nothing in the project files needs a version bump.

| When | What is published |
| --- | --- |
| A merge into `develop` | Nothing. The pull request was already built and tested |
| A merge into `main` | Nothing. It is built and tested |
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

Publishing uses [Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing): the workflow exchanges GitHub's sign-in token for a NuGet key that lasts one hour, so no key is stored. Set it up once:

1. On nuget.org, open your user name > **Trusted Publishing** and add a policy: repository owner `Clifftech123`, repository `Vifaa`, workflow file `release.yml`, environment `release`.
2. Add a repository secret `NUGET_USER` with your nuget.org user name (your profile name, not your email address).

A version on NuGet.org cannot be replaced or deleted, only unlisted. Try a preview tag first.

## Documentation site

The site at [clifftech123.github.io/Vifaa](https://clifftech123.github.io/Vifaa/) is built by DocFX from the guides in `docs/` and the documentation comments in the code. The setup is in `site/`.

It is published:

- after each release, by the release workflow
- when a push to `main` changes the guides, the site, the brand images or the public API files
- by hand: **Actions** > **Docs** > **Run workflow**, to fix the site without a new release

Set up once in the repository settings:

1. **Settings** > **Pages** > **Source** > **GitHub Actions**.
2. **Settings** > **Environments** > **github-pages** > **Add deployment branch or tag rule**: choose **Tag** and enter `v*`. The environment allows only `main` at first, so without this rule the release publishes the packages but not the site.

To preview it before you push:

```sh
dotnet tool restore
dotnet docfx site/docfx.json --serve
```

Then open http://localhost:8080. A broken link or a missing comment fails the build.
