'use strict';
const chapters=@@DATA@@;
const $=id=>document.getElementById(id), film=$('film'), still=$('still'), tabs=$('tabs'), seek=$('seek');
const pad=n=>String(n).padStart(2,'0'), stamp=n=>Math.floor(n/60)+':'+pad(Math.floor(n%60));
let unit=12,index=0,all=false,reading=true,done=false,nextFrame=0;
const toggleLoop=state=>{
  all=state;
  $('sequence').setAttribute('aria-pressed',String(all));
  $('sequence').textContent=all?'单看本景':'连看九景';
  seek.max=String(all?unit*chapters.length:unit);
};
function display(i) {
  index=i;
  const item=chapters[i];
  $('count').textContent='第'+('一二三四五六七八九'[i])+'景　/　'+(item.pair?'两侧合景':'一角入画')+'　·　'+(item.low?'下方':'上方');
  $('title').textContent=item.title;
  $('verse').textContent=item.verse;
  $('idea').textContent=item.words;
  $('motion').textContent=item.move;
  $('work').textContent=item.origin;
  $('object').textContent=item.museum+'　↗';
  $('object').href=item.link;
  for(let j=0;j<tabs.children.length;j++) tabs.children[j].setAttribute('aria-pressed',String(j===i));
  still.src=item.still;
  still.alt=item.title+'，'+item.verse;
}
function scale(p) {
  seek.value=String(Math.min(Number(seek.max), Math.max(0,p)));
  $('clock').textContent=stamp(Number(seek.value))+' / '+stamp(Number(seek.max));
}
function jump(i) {
  film.pause(); done=false; reading=true;labels();
  toggleLoop(false);
  display((chapters.length+i)%chapters.length);
  still.hidden=false;scale(0);
  $('status').textContent='';
}
function position() {
  if(reading||done) return;
  const now=film.currentTime;
  if(all) {
    const i=Math.min(chapters.length-1,Math.floor(now/unit));
    if(i!==index) display(i);
  }
  if(now>=unit*(all?chapters.length:index+1)-.12 || film.ended) {
    done=true;film.pause();still.hidden=false;
    scale(Number(seek.max));labels();return;
  }
  scale(all?now:now-index*unit);
}
function tick(){
  position();
  if(!film.paused&&!film.ended) nextFrame=requestAnimationFrame(tick);
}
function labels() {
  let title=film.paused?(done?'重播':'播放'):'暂停';
  $('playText').textContent=title;
  $('frame').setAttribute('aria-label',title+'当前画面');
  $('symbol').setAttribute('d',film.paused?'M3 1 L14 8 3 15Z':'M3 1H6V15H3Z M10 1H13V15H10Z');
}
function fallback() {
  still.hidden=false;
  $('status').textContent='当前浏览器未能播放这段视频，可继续翻阅静帧或打开单独的 MP4。';
}
async function play(rewind=false) {
  if(reading||done||rewind) {
    if(all) display(0);
    film.currentTime=unit*index+.24;
    scale(all?unit*index:0);
  }
  reading=false;done=false;
  try {await film.play()} catch(e) {if(e.name!=='AbortError') fallback()}
}
chapters.forEach((item,i)=>{
  const b=document.createElement('button'), num=document.createElement('span');
  num.textContent=pad(i+1); b.append(num,document.createTextNode(item.title));
  b.addEventListener('click',()=>jump(i));tabs.appendChild(b);
});
function flip() { if(film.paused) play(); else film.pause(); }
$('play').onclick=flip;$('frame').onclick=flip;
$('sequence').onclick=()=>{
  if(all){toggleLoop(false);if(done) jump(index);else position()}
  else {toggleLoop(true);play(true)}
};
seek.oninput=()=>{
  let local=Math.min(Number(seek.value),Number(seek.max)-.16);
  if(all) display(Math.min(chapters.length-1,Math.floor(local/unit)));
  reading=false;done=false;
  film.currentTime=(all?0:index*unit)+local;scale(local);labels();
};
film.addEventListener('playing',()=>{
  if(reading||done)return;
  still.hidden=true;labels();cancelAnimationFrame(nextFrame);tick();
});
film.addEventListener('seeked',()=>{if(!reading&&!done)still.hidden=true});
film.addEventListener('pause',()=>{cancelAnimationFrame(nextFrame);labels()});
film.addEventListener('ended',position);
film.addEventListener('error',fallback);
document.addEventListener('visibilitychange',()=>{if(document.hidden)film.pause()});
document.addEventListener('keydown',event=>{
  if(event.altKey||event.metaKey||event.ctrlKey||event.shiftKey||event.target===seek)return;
  if(event.key==='ArrowRight'||event.key==='ArrowLeft') {
    event.preventDefault();jump(index+(event.key==='ArrowRight'?1:-1));tabs.children[index].focus();
  }
});
jump(0);labels();
