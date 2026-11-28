"""Matched full-physics encounters; never rebuild this player while workers run."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--player',default='Build/Windows/WalkingHard.exe')
p.add_argument('--out',required=True)
p.add_argument('--seeds',nargs='+',type=int,default=[1741,4319])
a=p.parse_args()
player=Path(a.player).resolve(); out=Path(a.out).resolve(); out.mkdir(parents=True,exist_ok=False)
fingerprint=hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest()
manifest={'assemblySha256':fingerprint,'workers':2,'seeds':a.seeds,'builds':['greatsword','hammer','rifle','pistols','storm','sustain'],'batches':[]}

def run(seed,variant):
    folder=out/f'{variant}-{seed}'; folder.mkdir()
    args=[str(player),'-batchmode','-nographics','-formationReview','-formationBalance','-formationVariant',variant,'-seed',str(seed),'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
    started=time.monotonic()
    proc=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200)
    report=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'))
    result={'seed':seed,'variant':variant,'wallSeconds':time.monotonic()-started,'exitCode':proc.returncode,'report':report}
    assert proc.returncode==0 and report['passed'] and len(report['cases'])==18 and all(c['valid'] for c in report['cases']),result
    return result

with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
    futures=[pool.submit(run,seed,variant) for seed in a.seeds for variant in ['baseline','candidate']]
    for f in concurrent.futures.as_completed(futures):
        result=f.result();manifest['batches'].append(result)
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        print(result['variant'],result['seed'],len(result['report']['cases']),'valid encounters',flush=True)
print('All matched comparisons complete.',flush=True)
