#!/usr/bin/env python3
"""Writes the Jellyfin plugin repository manifest for a release.

Jellyfin reads a plugin repository as one JSON file listing every plugin and,
per plugin, every version it can install. The manifest is published as an
asset of each release, and Jellyfin is pointed at the one of the latest
release, so it has to carry every earlier version as well: the entries are
taken from the manifest of the previous release and the new version is put
in front of them.

Usage: manifest.py <previous manifest or ""> <meta.json> <zip> <download url> <timestamp> <output>
"""
import hashlib
import json
import sys


def main():
    previous_path, meta_path, zip_path, url, timestamp, output = sys.argv[1:7]

    with open(meta_path, encoding="utf-8") as fh:
        meta = json.load(fh)

    # Jellyfin checks the download against this MD5 before it installs anything.
    with open(zip_path, "rb") as fh:
        checksum = hashlib.md5(fh.read()).hexdigest()

    versions = []
    if previous_path:
        with open(previous_path, encoding="utf-8") as fh:
            for plugin in json.load(fh):
                if plugin.get("guid") == meta["guid"]:
                    versions = plugin.get("versions", [])

    # A rerun for the same version replaces its entry instead of listing it twice.
    versions = [v for v in versions if v.get("version") != meta["version"]]
    versions.insert(0, {
        "version": meta["version"],
        "changelog": meta.get("changelog", ""),
        "targetAbi": meta["targetAbi"],
        "sourceUrl": url,
        "checksum": checksum,
        "timestamp": timestamp,
    })

    manifest = [{
        "guid": meta["guid"],
        "name": meta["name"],
        "description": meta["description"],
        "overview": meta["overview"],
        "owner": meta["owner"],
        "category": meta["category"],
        "imageUrl": meta.get("imageUrl", ""),
        "versions": versions,
    }]

    with open(output, "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=2, ensure_ascii=False)
        fh.write("\n")


if __name__ == "__main__":
    main()
