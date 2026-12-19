"""Serve only the local Unity release output, including precompressed files."""
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import os

root = Path(__file__).resolve().parents[2] / 'Builds/VaultRelease'
os.chdir(root)

class Player(SimpleHTTPRequestHandler):
    def guess_type(self, path):
        ext = Path(path).suffix
        self.encoding = {'.gz': 'gzip', '.br': 'br'}.get(ext)
        plain = path[:-len(ext)] if self.encoding else path
        return {'.wasm': 'application/wasm', '.js': 'application/javascript',
                '.data': 'application/octet-stream'}.get(Path(plain).suffix, super().guess_type(plain))

    def end_headers(self):
        if getattr(self, 'encoding', None):
            self.send_header('Content-Encoding', self.encoding)
        super().end_headers()

if __name__ == '__main__':
    with ThreadingHTTPServer(('127.0.0.1', 18474), Player) as server:
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
