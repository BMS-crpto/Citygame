#!/usr/bin/env python3
"""Download the public Copernicus DEM GLO-90 tile covering the Lagos core bbox.

Uses only Python's standard library. The downloaded GeoTIFF is an external build
input and is deliberately not committed to Git.
"""
import argparse
import json
import os
import tempfile
import urllib.error
import urllib.request
from pathlib import Path

TILE = "Copernicus_DSM_COG_30_N06_00_E003_00_DEM"
BASE_URL = "https://copernicus-dem-90m.s3.eu-central-1.amazonaws.com"
URL = f"{BASE_URL}/{TILE}/{TILE}.tif"
SOURCE = "Copernicus DEM GLO-90"
LICENCE = "Copernicus DEM licence; retain provider attribution and licence terms."


def download(output_path, url=URL):
    destination = Path(output_path)
    destination.parent.mkdir(parents=True, exist_ok=True)
    request = urllib.request.Request(
        url,
        headers={"User-Agent": "REALMWIDE-terrain-pipeline/1.0", "Accept": "image/tiff,*/*"}
    )
    temporary = None
    try:
        with urllib.request.urlopen(request, timeout=60) as response:
            if response.status != 200:
                raise RuntimeError(f"DEM server returned HTTP {response.status}")
            content_type = response.headers.get("Content-Type", "").lower()
            if "text/html" in content_type or "application/xml" in content_type:
                raise RuntimeError(f"DEM URL returned an error document ({content_type}), not GeoTIFF")
            fd, temporary = tempfile.mkstemp(prefix=destination.name + ".", suffix=".part",
                                              dir=str(destination.parent))
            total = 0
            first_bytes = b""
            with os.fdopen(fd, "wb") as output:
                while True:
                    chunk = response.read(1024 * 1024)
                    if not chunk:
                        break
                    if len(first_bytes) < 4:
                        first_bytes += chunk[:4 - len(first_bytes)]
                    output.write(chunk)
                    total += len(chunk)
            if first_bytes not in (bytes.fromhex("49492a00"), bytes.fromhex("4d4d002a")):
                raise RuntimeError("Downloaded object does not have a valid TIFF header.")
            if total < 1024:
                raise RuntimeError("Downloaded object is unexpectedly small; refusing to keep it.")
        os.replace(temporary, destination)
        metadata = {
            "source": SOURCE,
            "tile": TILE,
            "url": url,
            "bytes": total,
            "licence_note": LICENCE,
            "note": "Cloud-Optimized GeoTIFF; inspect CRS, bounds and NoData before sampling."
        }
        metadata_path = Path(str(destination) + ".source.json")
        metadata_path.write_text(json.dumps(metadata, indent=2), encoding="utf-8")
        return metadata
    except (urllib.error.URLError, TimeoutError) as error:
        raise RuntimeError(f"Could not download Copernicus tile: {error}") from error
    finally:
        if temporary and os.path.exists(temporary):
            os.remove(temporary)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", default="data/dem/lagos-glo90.tif")
    parser.add_argument("--url", default=URL, help="Optional official tile URL override")
    args = parser.parse_args()
    result = download(args.output, args.url)
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
