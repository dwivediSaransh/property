"""Prepare local-only Property contract-parity artifacts from a real client commit."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess

INPUTS = ['apps/property-mobile/src/mobile-view.adapter.ts', 'apps/property-mobile/src/preview-locale.ts', 'apps/property-mobile/src/section-navigation.ts', 'apps/property-mobile/test/court-record-boundary.screen.test.ts', 'apps/property-mobile/test/ror-extract-boundary.screen.test.ts', 'apps/property-mobile/test/screen.test.ts', 'apps/property/src/app/buyer-intent.ts', 'apps/property/src/app/inquiry-draft.ts', 'apps/property/src/app/listing-detail.ts', 'apps/property/src/app/locale.ts', 'apps/property/src/app/search-filters.ts', 'apps/property/src/app/seller-draft.ts', 'apps/property/src/app/shortlist.ts', 'apps/property/src/app/verification-trust.ts', 'packages/property-foundation/src/index.ts', 'packages/property-foundation/src/public-status.ts']



def git(root, *args):
    return subprocess.check_output(["git", "-C", str(root), *args])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", required=True, type=Path, help="Canonical Coefficiant checkout")
    parser.add_argument("--revision", required=True, help="Exact canonical client commit SHA")
    parser.add_argument("--source-origin", required=True, help="Expected configured origin from the authorized client checkout")
    args = parser.parse_args()
    source = args.source.resolve()
    root = Path(__file__).resolve().parents[1]
    if Path(git(source, "rev-parse", "--show-toplevel").decode().strip()).resolve() != source:
        raise ValueError("Expected canonical client checkout root")
    if git(source, "remote", "get-url", "origin").decode().strip() != args.source_origin:
        raise ValueError("Unexpected client origin")
    if not re.fullmatch(r"[0-9a-fA-F]{40}", args.revision):
        raise ValueError("Use an exact 40-character Git commit")
    git(source, "cat-file", "-e", args.revision + "^{commit}")
    projection = root / ".property-parity"
    if projection.resolve() != projection or projection.exists():
        raise ValueError("Local parity projection must be absent; preserve or remove only its generated files before refreshing")
    tool = source / "node_modules/typescript/bin/tsc"
    if not tool.is_file():
        raise ValueError("Build tooling missing; install canonical source dependencies through normal workflow")
    raw = {path: git(source, "show", args.revision + ":" + path) for path in INPUTS}
    projection.mkdir()
    for rel, data in raw.items():
        out = projection / rel
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_bytes(data)
    status = projection / "packages/property-foundation/src/public-status.ts"
    dist = projection / "packages/property-foundation/dist"
    types = projection / "empty-types"
    types.mkdir()
    subprocess.run(["node", str(tool), "--target", "ES2022", "--module", "commonjs",
                    "--strict", "--skipLibCheck", "--typeRoots", str(types), "--outDir", str(dist),
                    str(status)], check=True)
    artifact = dist / "public-status.js"
    if not artifact.is_file():
        raise ValueError("Shared foundation export did not compile")
    manifest = {"revision": args.revision, "fixtureHashes": {p: hashlib.sha256(b).hexdigest() for p,b in raw.items()},
                "foundationArtifactSha256": hashlib.sha256(artifact.read_bytes()).hexdigest(),
                "localOnly": True, "note": "Cross-layer inspection inputs; never stage or deploy source snapshots."}
    (projection / "manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print("Prepared exact local-only client revision:", args.revision, "inputs:", len(raw))


if __name__ == "__main__":
    main()
