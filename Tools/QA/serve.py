"""Serve only the local Unity release output, including precompressed files."""
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import os, argparse

def build_root():
    parser=argparse.ArgumentParser()
    parser.add_argument('--studies',action='store_true',help='Serve the Phase 2.5 review player')
    parser.add_argument('--run',action='store_true',help='Serve the Crown of Hours dungeon')
    parser.add_argument('--explore',action='store_true',help='Serve the Phase 4 connected dungeon')
    parser.add_argument('--depth',action='store_true',help='Serve the Phase 5 release')
    parser.add_argument('--circuit',action='store_true',help='Serve the Phase 6 player')
    args=parser.parse_args()
    build='CircuitWeb' if args.circuit else 'DepthWeb' if args.depth else 'ExploreWeb' if args.explore else 'CrownWeb' if args.run else 'StudyWeb' if args.studies else 'VaultRelease'
    return Path(__file__).resolve().parents[2] / 'Builds' / build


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
    os.chdir(build_root())
    with ThreadingHTTPServer(('127.0.0.1', 18474), Player) as server:
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
