"""Bundle local renderer outputs into a single offline booklet. No browser or network."""
import base64
import hashlib
import json
from pathlib import Path
from urllib.parse import urlsplit

TOOLS = Path(__file__).resolve().parent
PROJECT = TOOLS.parent
DOCS = PROJECT / 'docs'
OUT = PROJECT / 'tests' / 'out' / 'album'
PAIRED = {'mountains', 'morning', 'grove', 'pond'}


def encoded(raw):
    return base64.b64encode(raw).decode('ascii')


def main():
    scenes = json.loads((TOOLS / 'paintings.json').read_text('utf-8'))
    assert len(scenes) == 9
    source = (PROJECT / 'tests' / 'Preview.cs').read_text('utf-8')
    renderer = (PROJECT / 'src' / 'Garden.cs').read_text('utf-8')
    seen = set()
    for i, item in enumerate(scenes):
        assert item['code'] not in seen and urlsplit(item['link']).scheme == 'https'
        assert '"'+item['title']+'"' in renderer and '"'+item['artist']+'"' in renderer
        assert item['verse'] in source and item['origin'] in source
        seen.add(item['code'])
        poster = (OUT / f'page-{i}.png').read_bytes()
        assert poster.startswith(b'\x89PNG') and len(poster) < 2_000_000
        item['still'] = 'data:image/png;base64,' + encoded(poster)
        item['pair'] = item['code'] in PAIRED
        item['low'] = item['code'] in {'pond','mountains'}
    contents = json.dumps(scenes, ensure_ascii=False, separators=(',', ':')).replace('<', '\\u003c')
    js = (TOOLS / 'album.js').read_text('utf-8').strip().replace('@@DATA@@', contents)
    digest = encoded(hashlib.sha256(js.encode('utf-8')).digest())
    film = (DOCS / 'Dapple.mp4').read_bytes()
    assert film[4:8] == b'ftyp' and len(film) < 20_000_000
    html = (TOOLS / 'album.html.in').read_text('utf-8').strip()
    html = html.replace('@@HASH@@', digest).replace('@@MOVIE@@', encoded(film))
    page = html + '\n<script>' + js + '</script>\n</body>\n</html>\n'
    assert '@@' not in page and page.count('<script>') == 1
    target = DOCS / '九景.html'
    target.write_bytes(page.encode('utf-8'))
    print(target.name, target.stat().st_size, 'bytes |', len(scenes), 'scenes | self-contained')


if __name__ == '__main__':
    main()
