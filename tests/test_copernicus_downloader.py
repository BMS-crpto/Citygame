import importlib.util
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch
from io import BytesIO

SCRIPT = Path(__file__).resolve().parents[1] / "tools" / "download_copernicus_lagos_dem.py"
SPEC = importlib.util.spec_from_file_location("download_copernicus_lagos_dem", SCRIPT)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class FakeResponse:
    status = 200
    headers = {"Content-Type": "image/tiff"}

    def __init__(self, payload):
        self.stream = BytesIO(payload)

    def __enter__(self):
        return self

    def __exit__(self, *_args):
        return False

    def read(self, size=-1):
        return self.stream.read(size)


class CopernicusDownloaderTests(unittest.TestCase):
    def test_download_saves_tiff_and_provenance(self):
        payload = bytes.fromhex("49492a00") + b"x" * 2048
        with tempfile.TemporaryDirectory() as folder:
            destination = Path(folder) / "lagos.tif"
            with patch.object(MODULE.urllib.request, "urlopen",
                              return_value=FakeResponse(payload)):
                result = MODULE.download(destination)
            self.assertEqual(destination.read_bytes(), payload)
            self.assertEqual(result["tile"], MODULE.TILE)
            self.assertTrue(Path(str(destination) + ".source.json").exists())

    def test_download_rejects_non_tiff_response(self):
        with tempfile.TemporaryDirectory() as folder:
            destination = Path(folder) / "bad.tif"
            with patch.object(MODULE.urllib.request, "urlopen",
                              return_value=FakeResponse(b"not a tiff" * 100)):
                with self.assertRaisesRegex(RuntimeError, "TIFF header"):
                    MODULE.download(destination)
            self.assertFalse(destination.exists())


if __name__ == "__main__":
    unittest.main()
