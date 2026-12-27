"""Bundle local renderer outputs into a single offline booklet. No browser or network."""
import base64
import hashlib
from html import escape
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


def require(condition, message):
    if not condition:
        raise ValueError(message)


def local(path):
    require(path.resolve() == path and path.is_relative_to(PROJECT), 'Unexpected linked path')
    if path.exists():
        require(path.is_file() and path.stat().st_nlink == 1, 'Expected a regular unlinked file')
    return path


def main():
    scenes = json.loads(local(TOOLS / 'paintings.json').read_text('utf-8'))
    require(len(scenes) == 9, 'Expected nine scenes')
    source = local(PROJECT / 'tests' / 'Preview.cs').read_text('utf-8')
    renderer = local(PROJECT / 'src' / 'Garden.cs').read_text('utf-8')
    seen = set()
    for i, item in enumerate(scenes):
        link = urlsplit(item['link'])
        require(item['code'] not in seen and link.scheme == 'https' and link.hostname
                and link.username is None and link.password is None, 'Invalid or duplicate scene')
        require('"'+item['title']+'"' in renderer and '"'+item['artist']+'"' in renderer,
                'Scene metadata does not match the renderer')
        require(item['verse'] in source and item['origin'] in source, 'Caption mismatch')
        seen.add(item['code'])
        poster = local(OUT / f'page-{i}.png').read_bytes()
        require(poster.startswith(b'\x89PNG\r\n\x1a\n') and len(poster) < 2_000_000, 'Invalid poster')
        item['still'] = 'data:image/png;base64,' + encoded(poster)
        item['pair'] = item['code'] in PAIRED
        item['low'] = item['code'] in {'pond','mountains'}
    contents = json.dumps(scenes, ensure_ascii=False, separators=(',', ':')).replace('<', '\\u003c')
    js = local(TOOLS / 'album.js').read_text('utf-8').strip().replace('@@DATA@@', contents)
    digest = encoded(hashlib.sha256(js.encode('utf-8')).digest())
    film = local(DOCS / 'Dapple.mp4').read_bytes()
    require(film[4:8] == b'ftyp' and len(film) < 20_000_000, 'Invalid video')
    html = local(TOOLS / 'album.html.in').read_text('utf-8').strip()
    notices = [line for line in local(PROJECT / 'NOTICE').read_text('utf-8').splitlines()
               if line.startswith('Required Notice:')]
    license_url = 'https://polyformproject.org/licenses/noncommercial/1.0.0'
    require(len(notices) >= 3 and license_url in html, 'Missing distribution terms')
    require(all(line.encode('utf-8') in film for line in notices + [license_url]),
            'Missing film credits. Rebuild the film with tools/make-demo.ps1.')
    html = html.replace('@@NOTICES@@', '<br>'.join(map(escape, notices)))
    html = html.replace('@@HASH@@', digest).replace('@@MOVIE@@', encoded(film))
    page = html + '\n<script>' + js + '</script>\n</body>\n</html>\n'
    require('@@' not in page and page.count('<script>') == 1, 'Invalid gallery template')
    target = local(DOCS / '九景.html')
    target.write_bytes(page.encode('utf-8'))
    print(target.name, target.stat().st_size, 'bytes |', len(scenes), 'scenes | self-contained')


if __name__ == '__main__':
    main()
