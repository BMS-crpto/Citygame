#!/usr/bin/env python3
"""Sample a source DEM onto the exact local grid used by convert_lagos_osm.py.

Requires rasterio and numpy. Input is a georeferenced DEM (normally GeoTIFF).
The output is a north-up, 16-bit binary PGM ready for build-world-map-pack.js.
"""
import argparse
import json
import math
import struct
from pathlib import Path

ORIGIN_LAT = 6.5244
ORIGIN_LON = 3.3792
METRES_PER_DEG_LAT = 111132.0
METRES_PER_DEG_LON = 111320.0 * math.cos(math.radians(ORIGIN_LAT))
DEFAULT_BBOX = (6.42, 3.30, 6.55, 3.50)


def local_xy(lon, lat):
    return ((lon - ORIGIN_LON) * METRES_PER_DEG_LON,
            (lat - ORIGIN_LAT) * METRES_PER_DEG_LAT)


def grid_sample_coordinates(bbox, resolution):
    south, west, north, east = bbox
    if not (south < north and west < east):
        raise ValueError("bbox must be south, west, north, east with positive area")
    if resolution < 33 or resolution > 513 or ((resolution - 1) & (resolution - 2)) != 0:
        raise ValueError("resolution must be 2^n + 1 between 33 and 513")
    xmin, zmin = local_xy(west, south)
    xmax, zmax = local_xy(east, north)
    coords = []
    for row in range(resolution):
        z = zmax - (zmax - zmin) * row / (resolution - 1)
        lat = ORIGIN_LAT + z / METRES_PER_DEG_LAT
        for col in range(resolution):
            x = xmin + (xmax - xmin) * col / (resolution - 1)
            lon = ORIGIN_LON + x / METRES_PER_DEG_LON
            coords.append((lon, lat))
    return coords, (xmin, zmin, xmax, zmax)


def write_pgm(path, values, width, height):
    if len(values) != width * height:
        raise ValueError("sample count does not match PGM dimensions")
    with Path(path).open("wb") as stream:
        stream.write(f"P5\\n{width} {height}\\n65535\\n".encode("ascii"))
        for value in values:
            stream.write(struct.pack(">H", int(value)))


def prepare(input_path, output_path, bbox=DEFAULT_BBOX, resolution=513):
    try:
        import numpy as np
        import rasterio
        from rasterio.enums import Resampling
        from rasterio.vrt import WarpedVRT
    except ImportError as exc:
        raise RuntimeError("Install rasterio and numpy first: python -m pip install rasterio numpy") from exc

    coordinates, bounds = grid_sample_coordinates(bbox, resolution)
    with rasterio.open(input_path) as source:
        source_crs = str(source.crs) if source.crs else None
        if source.crs is None:
            raise ValueError("Input DEM has no CRS; refusing to guess its coordinate system")
        with WarpedVRT(source, crs="EPSG:4326", resampling=Resampling.bilinear) as geographic:
            samples = list(geographic.sample(coordinates, indexes=1, masked=True))
            values = np.asarray([float(sample[0]) for sample in samples], dtype=np.float64)
            masks = np.asarray([bool(np.ma.getmaskarray(sample)[0]) for sample in samples])
            if masks.any() or not np.isfinite(values).all():
                raise ValueError(
                    f"DEM does not provide valid elevation for all {len(values)} grid points; "
                    "use a source raster covering the entire requested bbox"
                )

    minimum = float(values.min())
    maximum = float(values.max())
    if not math.isfinite(minimum) or not math.isfinite(maximum) or maximum <= minimum:
        raise ValueError("DEM samples have no usable elevation range")
    quantized = np.rint((values - minimum) / (maximum - minimum) * 65535).astype(np.uint16)
    write_pgm(output_path, quantized, resolution, resolution)

    xmin, zmin, xmax, zmax = bounds
    metadata = {
        "input": str(Path(input_path)),
        "output": str(Path(output_path)),
        "source_crs": source_crs,
        "bbox": {"south": bbox[0], "west": bbox[1], "north": bbox[2], "east": bbox[3]},
        "origin": {"lat": ORIGIN_LAT, "lon": ORIGIN_LON},
        "local_bounds_metres": {"min_x": xmin, "min_z": zmin, "max_x": xmax, "max_z": zmax},
        "terrain_size": {"x": xmax - xmin, "z": zmax - zmin},
        "resolution": resolution,
        "min_elevation_metres": minimum,
        "max_elevation_metres": maximum,
        "sample_count": int(values.size),
        "row_order": "north_to_south"
    }
    metadata_path = str(output_path) + ".metadata.json"
    Path(metadata_path).write_text(json.dumps(metadata, indent=2), encoding="utf-8")
    return metadata


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input_dem", help="Georeferenced source DEM, e.g. GeoTIFF")
    parser.add_argument("output_pgm", help="Output 16-bit PGM path")
    parser.add_argument("--resolution", type=int, default=513)
    parser.add_argument("--bbox", nargs=4, type=float, default=DEFAULT_BBOX,
                        metavar=("SOUTH", "WEST", "NORTH", "EAST"))
    args = parser.parse_args()
    result = prepare(args.input_dem, args.output_pgm, tuple(args.bbox), args.resolution)
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
