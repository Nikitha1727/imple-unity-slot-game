"""Serve the generated Unity build locally using Python's standard library."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

build = Path(__file__).resolve().parents[1] / "Build" / "WebGL"
if not (build / "index.html").exists():
    raise SystemExit("No WebGL build yet. In Unity choose Slot Game > Build WebGL first.")
handler = partial(SimpleHTTPRequestHandler, directory=str(build))
print("Slot Game: http://localhost:8000 (Ctrl+C to stop)")
try:
    ThreadingHTTPServer(("127.0.0.1", 8000), handler).serve_forever()
except KeyboardInterrupt:
    pass
