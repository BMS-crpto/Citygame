import importlib.util
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / "tools" / "prepare_lagos_dem.py"
SPEC = importlib.util.spec_from_file_location("prepare_lagos_dem", SCRIPT)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class LagosDemGridTests(unittest.TestCase):
    def test_grid_uses_same_local_origin_as_osm_exporter(self):
        coords, bounds = MODULE.grid_sample_coordinates((6.42, 3.30, 6.55, 3.50), 33)
        center = coords[(33 // 2) * 33 + (33 // 2)]
        self.assertAlmostEqual(center[0], (3.30 + 3.50) / 2, places=5)
        self.assertAlmostEqual(center[1], (6.42 + 6.55) / 2, places=5)
        self.assertLess(bounds[0], bounds[2])
        self.assertLess(bounds[1], bounds[3])

    def test_grid_is_north_up(self):
        coords, _ = MODULE.grid_sample_coordinates((6.42, 3.30, 6.55, 3.50), 33)
        self.assertGreater(coords[0][1], coords[-1][1])

    def test_invalid_resolution_is_rejected(self):
        with self.assertRaises(ValueError):
            MODULE.grid_sample_coordinates((6.42, 3.30, 6.55, 3.50), 500)

    def test_invalid_bbox_is_rejected(self):
        with self.assertRaises(ValueError):
            MODULE.grid_sample_coordinates((6.55, 3.30, 6.42, 3.50), 33)


if __name__ == "__main__":
    unittest.main()
