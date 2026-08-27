# AssetForge embedded package

Version 0.1.0, copied on 2026-08-27 from the project's existing sibling package
`Shared/UnityPackages/com.gustavos.assetforge` (Gustavos).

Included: Editor sources, assembly definition, package manifest, existing Unity GUID metadata.
Excluded: historical machine-specific roadmap. No binaries, generated assets, credentials,
or external model environments are included. The optional generative bridge connects only
when explicitly invoked, to `http://127.0.0.1:8788`; it is not required for player builds.

Local adjustments: declared the existing glTFast dependency; changed the optional headless
asset test output from an absolute machine path to project-local `Logs/AssetForgeHeadlessTest`.
This package is project-owned source, not a newly licensed third-party dependency.
