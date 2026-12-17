$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$html=@'
<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Gaea 3 · 节点中英速查</title>
<style>
:root{color-scheme:dark;--ink:#f1f3ed;--mint:#acdcca;--line:#344141}
*{box-sizing:border-box}body{background:#101718;color:var(--ink);font:15px/1.6 "Segoe UI","Microsoft YaHei UI",sans-serif;margin:0}main{width:min(1060px,94%);margin:auto}header{padding:42px 8px 16px;border-bottom:1px solid var(--line);background:linear-gradient(120deg,transparent 25%,#20373566);position:relative;overflow:hidden}header svg{position:absolute;right:0;bottom:0;width:45%;opacity:.46;pointer-events:none}h1{letter-spacing:.04em;font-size:clamp(25px,4vw,38px);margin:0 0 6px}p{color:#b6c6c4;margin:6px 0}small{font:600 12px Consolas,monospace;color:var(--mint);letter-spacing:.15em}a{color:var(--mint);text-decoration:none}a:hover{text-decoration:underline}nav{position:sticky;top:0;z-index:1;background:#101718;padding:17px 0 10px}input,button,select{border:1px solid #455956;background:#192324;color:var(--ink);font:inherit;border-radius:7px;padding:10px}button{cursor:pointer;padding:6px 11px}button:hover,button:focus-visible{color:#10221d;background:var(--mint)}.bar{display:flex;gap:8px}input{flex:1;min-width:0}#count{font-size:13px;color:#aabbb6;padding:7px 0 0}table{width:100%;border-collapse:collapse;text-align:left}th{font-weight:400;color:#9badac;font-size:13px}td,th{padding:10px 9px;border-bottom:1px solid #2a3838}td:first-child{font-weight:600}td:nth-child(2),code{font-family:Consolas,monospace;overflow-wrap:anywhere}code{color:#e7c58d}tr:hover{background:#1b2a29}footer{padding:25px 0 50px;color:#b6c6c4}kbd{color:#f6d599}#note{color:#f7d69d}#hot{display:flex;align-items:center;gap:7px;flex-wrap:wrap;margin-top:14px}#hot button{font-size:13px} @media(max-width:650px){body{font-size:13px}td,th{padding:9px 4px}td:nth-child(4),th:nth-child(4),header svg{display:none}button,select{padding:6px}header{padding-top:18px}}
</style>
<main><header><svg viewBox="0 0 440 166" fill="none" stroke="#7cc7ac"><path d="M0 160L76 98 115 121 206 36 247 79 276 54 361 120 391 96 450 142 M8 165L76 110 118 133 206 46 248 92 278 64 361 132 394 108 450 154 M26 166L77 122 121 145 206 58 244 106 279 75 359 143 395 121 450 166 M45 166L77 134 123 157 205 71 243 119 281 85 360 156 397 131 446 169 M62 166L78 147 119 170 205 84 242 132 282 97 358 168 398 142 430 169 M139 168L204 98 241 145 283 108 341 166 M155 168L202 112 240 158 284 121 328 168 M168 168L202 126 236 168 M248 166L285 133 311 167"/></svg>
<small>GAEA 3.0.0.3000　 /　中文补丁　1.0</small><h1>节点中英速查</h1>
<p>输入中文查英文名。点击「复制」后，可粘贴到 Gaea 的节点搜索框。</p><p>在 Gaea 内按 <kbd>Ctrl + Alt + Shift + L</kbd> 切换中英文。</p>
<div id="hot">山脉练习 <button>山脉</button><button>扭曲</button><button>水力侵蚀</button><button>热力风化</button><button>Unreal</button></div></header>
<nav><div class="bar"><input type="search" id="q" placeholder="中文、英文或快捷码，如山脉 / MountainRange / mr" aria-label="搜索节点"><select id="cat" aria-label="分类"><option value="">所有分类</option></select><button id="clear">重置</button></div><div id="count" role="status"></div></nav>
<table><thead><tr><th>中文</th><th>英文名</th><th>快捷码</th><th>分类</th><th>操作</th><th>造物集</th></tr></thead><tbody>
'@
$lines=foreach($row in [IO.File]::ReadAllLines("$PSScriptRoot\index.tsv")){
    $n,$zh,$code,$cat,$url=$row.Split([char]9)
    if($n -notmatch '^[a-z0-9]+$' -or $zh -match '[<>&]' -or $code -match '[^a-z0-9]' -or $cat -match '[<>&]'){throw $row}
    $link='—'
    if($url){
        if($url -notmatch '^/3gaea3/5-nodes/[a-zA-Z0-9_./-]+\.html$'){throw $url}
        $link="<a href='https://docs.zaovu.com$url' target='_blank' rel='noopener noreferrer'>手册 ↗</a>"
    }
    "<tr><td>$zh</td><td>$n</td><td><code>$code</code></td><td>$cat</td><td><button>复制</button></td><td>$link</td></tr>"
}
$tail=@'
</tbody></table>
<footer>节点及快捷码参考 <a href="https://docs.zaovu.com/3gaea3/" target="_blank" rel="noopener noreferrer">造物集《Gaea 3 手册》</a>。补充项来自本机帮助目录，可能是旧节点或内部条目。空白快捷码表示手册目录未标注。搜索离线运行，点击手册链接时才联网。<p id="note"></p></footer>
</main>
<script>
const by=id=>document.getElementById(id), rows=Array.from(document.querySelectorAll('tbody tr')), q=by('q'),cat=by('cat'),tidy=s=>s.toLowerCase().replace(/[\s_-]/g,'');
for(let item of new Set(rows.map(r=>r.cells[3].textContent)))cat.add(new Option(item,item));
function search(){let n=0,v=tidy(q.value);for(let row of rows){let [a,b,c,d]=Array.from(row.cells,z=>z.textContent);row.hidden=!!((cat.value&&cat.value!==d)||(v&&!tidy(a+b).includes(v)&&tidy(c)!==v));if(!row.hidden)n++}by('count').textContent=n?'显示 '+n+' / '+rows.length+' 个条目':'没有匹配的节点，请尝试英文名称或重置分类。'}
q.oninput=cat.onchange=search;by('clear').onclick=()=>{q.value=cat.value='';search();q.focus()};
document.querySelectorAll('#hot button').forEach(b=>b.onclick=()=>{q.value=b.textContent;cat.value='';search()});
rows.forEach(r=>r.querySelector('button').onclick=async function(){let t=r.cells[1];try{await navigator.clipboard.writeText(t.textContent);this.textContent='已复制'}catch(e){let range=document.createRange();range.selectNodeContents(t);getSelection().removeAllRanges();getSelection().addRange(range);this.textContent='按 Ctrl+C'}setTimeout(()=>this.textContent='复制',1800)});
search()
</script></html>
'@
[IO.File]::WriteAllText("$root\节点中英速查.html",$html+($lines -join [Environment]::NewLine)+$tail,[Text.UTF8Encoding]::new($false))
