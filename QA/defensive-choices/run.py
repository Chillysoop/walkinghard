"""Matched six-encounter Full PhysX journeys; never touches the player's profile."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--mode',choices=['pilot','matrix','core','confirm','pivot'],default='pilot');a=p.parse_args()
root=Path(__file__).resolve().parents[2];out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
player=root/'Build/Windows/WalkingHard.exe';jobs=[]
if a.mode in ['pilot','core']:
    jobs=[('progression',['-progressionReview','-progressionChecks'],'checks'),('loadout',['-loadoutChecks'],'loadout')]
if a.mode=='core':
    prior=json.loads((root/'QA/build-readability/initial-validation.json').read_text())
    jobs += [(c['build']+'-'+str(c['seed']),['-vectorQA','-qaBuild',c['build'],'-seed',str(c['seed'])],'core') for c in prior['core']]
cases=[(4319,'unlocked','sever')] if a.mode=='pilot' else []
if a.mode=='confirm':cases=[(4319,'unlocked','sever')]*3
if a.mode=='pivot':cases=[(83104,'unlocked','pinball')]
if a.mode=='matrix':
    seeds=[1741,4319,83100,83101,83102,83103,83104,83105]
    cases=[(seed,'unlocked',policy) for seed in seeds for policy in ['sever','gun','pinball']]
    cases += [(seed,'fresh','sever') for seed in seeds[:4]]
for trial,(seed,pool,policy) in enumerate(cases):
    for old in [True,False]:
        flags=['-progressionReview','-progressionEncounters','6','-seeds',str(seed),'-pool',pool,'-journeyPolicy',policy]
        if old:flags+=['-originalDefenseDraft']
        jobs.append((f'{policy}-{pool}-{seed}-'+('old' if old else 'new')+(f'-repeat-{trial}' if a.mode=='confirm' else ''),flags,'journey'))
workers=1 if a.mode in ['confirm','pivot'] else 4
manifest={'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'mode':a.mode,'workers':workers,'encounterLimit':6,'jobs':[]}
started=time.monotonic()
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();row={'name':name,'kind':kind}
    cmd=[str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
    try:
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=300).returncode
        if kind=='journey':
            row['samples']=[json.loads(s) for s in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if s]
            row['passed']=len(row['samples'])==1 and row['samples'][0]['valid'] and row['samples'][0]['encounterLimit']==6
        elif kind=='core':
            row['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));row['passed']=row['report']['passed']
        else:
            path=folder/'checks.txt' if kind=='checks' else player.parent/'LoadoutReview/model-checks.txt'
            row['checks']=path.read_text(encoding='utf-8-sig');row['passed']=bool(row['checks'])
        row['passed']=row['passed'] and row['exitCode']==0
    except Exception as e:row['failure']=repr(e);row['passed']=False
    row['wallSeconds']=time.monotonic()-t;return row
with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        r=f.result();manifest['jobs'].append(r);manifest['wallSeconds']=time.monotonic()-started
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        sample=r.get('samples',[{}])[0];print(r['name'],r['passed'],sample.get('result',''),sample.get('wave',''),round(sample.get('health',0),1),r.get('failure',''),flush=True)
assert all(r['passed'] for r in manifest['jobs']),'Initial failures remain in results.json'
