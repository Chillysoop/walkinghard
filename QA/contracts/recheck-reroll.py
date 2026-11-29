import concurrent.futures,json,subprocess,time
from pathlib import Path
player=Path.home()/'Games/WalkingHard/Current/WalkingHard.exe';out=Path('QA/contracts/work-reroll').resolve();out.mkdir(exist_ok=False)
def run(smart):
 p=out/('projected' if smart else 'scripted');p.mkdir();args=[str(player),'-batchmode','-nographics','-vectorQA','-seed','1741','-qaBuild','reroll','-saveDirectory',str(p/'profile'),'-qaOutput',str(p/'report.json'),'-logFile',str(p/'player.log')]
 if smart:args+=['-qaSmartReroll']
 rc=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=120).returncode
 r=json.loads((p/'report.json').read_text(encoding='utf-8-sig'));print(p.name,rc,r['result'],r['health'],r['mechanicAssertions'],flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:list(pool.map(run,[False,True]))
