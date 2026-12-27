"""Optional offline check using a temporary Playwright test profile. No existing tabs."""
import os
import time
import json
from pathlib import Path
if not __debug__:
    raise RuntimeError("Browser checks require assertions. Run Python without -O or -OO.")

from playwright.sync_api import sync_playwright

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'tests'/'out'
if OUT.resolve()!=OUT or any(p.is_symlink() or p.resolve()!=p or (p.exists() and p.stat().st_nlink!=1)
                             for p in [OUT/'book.png', OUT/'book-mobile.png']):
    raise ValueError('Unexpected linked browser output')
OUT.mkdir(exist_ok=True)
pagefile=ROOT/'docs'/'九景.html'
edge=Path(os.environ.get('ProgramFiles(x86)') or os.environ['ProgramFiles'])/'Microsoft'/'Edge'/'Application'/'msedge.exe'
chapters=json.loads((ROOT/'tools'/'paintings.json').read_text('utf-8'))
os.environ['TEMP']=os.environ['TMP']=str(OUT)
with sync_playwright() as pw:
    app=pw.chromium.launch(executable_path=str(edge), headless=True, chromium_sandbox=True,
       args=['--disable-background-networking','--no-first-run','--disable-component-update','--disable-sync'])
    try:
        context=app.new_context(offline=True, viewport={'width':1392,'height':864}, locale='zh-CN')
        web=context.new_page()
        errors=[]
        remote=[]
        web.on('pageerror',lambda err:errors.append(str(err)[:150]))
        web.on('console',lambda m:errors.append(m.text[:150]) if m.type=='error' else None)
        web.on('request',lambda r:remote.append(r.url[:60]) if r.url.startswith(('http:','https:')) else None)
        web.set_default_timeout(8500)
        def until(expr,arg=None):
            predicate=expr if '=>' in expr else '() => ('+expr+')'
            stop=time.monotonic()+8
            while time.monotonic()<stop:
                if web.evaluate(predicate,arg):
                    return
                time.sleep(.07)
            print(web.locator('#title').inner_text(),web.locator('video').evaluate('v=>[v.currentTime,v.paused]'),errors[:2])
            raise AssertionError(expr)
        web.goto(pagefile.as_uri(),wait_until='domcontentloaded')
        until("document.querySelectorAll('nav button').length===9")
        until("document.getElementById('still').naturalWidth===1280")
        until("document.getElementById('film').readyState>=1")
        assert web.locator('#film').evaluate('(e)=>Math.abs(e.duration-108)<.02 && e.paused && e.muted')
        web.screenshot(path=str(OUT/'book.png'),full_page=True)
        for i,item in enumerate(chapters):
            web.locator('nav button').nth(i).click()
            assert web.locator('#title').inner_text()==item['title']
            assert web.locator('#still').get_attribute('alt')==item['title']+'，'+item['verse']
            assert web.locator('#verse').text_content()==item['verse']
            assert web.locator('#idea').text_content()==item['words']
            assert web.locator('#motion').text_content()==item['move']
            assert web.locator('#work').text_content()==item['origin']
            assert web.locator('#object').get_attribute('href')==item['link']
            height='下方' if item['code'] in {'pond','mountains'} else '上方'
            assert web.locator('#count').inner_text().endswith(height)
            assert set(web.locator('#object').get_attribute('rel').split())>={'noopener','noreferrer'}
            web.locator('#play').click()
            until('t=>{let f=document.querySelector("video");return !f.paused && f.currentTime>t+.42 && f.currentTime<t+5}',arg=i*12)
            web.locator('#play').click()
            assert web.locator('video').evaluate('(v)=>v.paused')
            assert not web.locator('#status').inner_text()
        print('9 chapters, 9 citations, playback and pause OK')
        web.get_by_role('button',name='连看九景').click()
        until("document.getElementById('film').currentTime<2 && !document.getElementById('film').paused")
        web.locator('#seek').evaluate("(el)=>{el.value=47.83;el.dispatchEvent(new Event('input'))}")
        until("document.getElementById('title').textContent==='隙光'")
        web.locator('#sequence').click()
        web.locator('#seek').evaluate("(el)=>{el.value=11.5;el.dispatchEvent(new Event('input'))}")
        until("document.getElementById('film').paused && document.getElementById('playText').textContent==='重播'")
        web.locator('#play').click()
        until("document.getElementById('film').currentTime<49.5")
        web.locator('nav button').nth(6).click()
        web.keyboard.press('ArrowRight')
        assert web.locator('#title').inner_text()=='松间雾'
        web.keyboard.press('ArrowLeft')
        assert web.locator('#title').inner_text()=='朝颜'
        for w,h in [(1920,1080),(1280,720),(960,740),(810,980),(390,844),(320,640)]:
            web.set_viewport_size(dict(width=w,height=h))
            layout=web.evaluate('({w:document.documentElement.scrollWidth, h:document.documentElement.scrollHeight})')
            print('width', w, layout)
            assert layout['w']<=w
            assert web.locator('#verse').is_visible()==(w<=1050)
            if w==390:
                web.screenshot(path=str(OUT/'book-mobile.png'),full_page=True)
        for i,item in enumerate(chapters):
            web.locator('nav button').nth(i).click()
            verse=web.locator('#verse')
            assert verse.inner_text()==item['verse']
            assert verse.evaluate('el=>el.scrollWidth<=el.clientWidth && el.clientHeight<=parseFloat(getComputedStyle(el).lineHeight)+1')
        web.locator('summary').click()
        assert web.locator('details[open]').count()==1
        for line in (ROOT/'NOTICE').read_text('utf-8').splitlines():
            if line.startswith('Required Notice:'):
                assert line in web.locator('details').inner_text()
        print('external requests',len(remote),'errors',len(errors),errors[:2])
        assert not remote and not errors
    finally:
        app.close()
