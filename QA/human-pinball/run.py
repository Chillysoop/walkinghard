"""Native Unity comparisons. Immutable player, isolated profiles, bounded workers."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--mode',choices=['matrix','confirm','journeys','native','checks'],default='matrix');p.add_argument('--seed',type=int,default=4319);p.add_argument('--rank',type=int,default=1);a=p.parse_args()
root=Path(__file__).resolve().parents[2];player=root/'Build/Windows/WalkingHard.exe';out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
jobs=[]
if a.mode=='matrix':
    jobs=[(f'{mode}-{seed}-{rank}',['-pinballReview','-seed',str(seed),'-pinballRank',str(rank)]+(['-pinballFast'] if mode=='fast' else []),'report') for mode in ['full','fast'] for seed in [1741,4319] for rank in [1,3,5]]
elif a.mode=='confirm':
    jobs=[(f'full-{a.seed}-{a.rank}-repeat-{i}',['-pinballReview','-seed',str(a.seed),'-pinballRank',str(a.rank)],'report') for i in range(3)]
elif a.mode=='journeys':
    jobs=[(f'journey-{pool}',['-progressionReview','-seeds','1741','-pool',pool,'-journeyPolicy','pinball'],'journey') for pool in ['fresh','legacy','unlocked']]
elif a.mode=='checks':
    prior=json.loads((root/'QA/build-readability/initial-validation.json').read_text(encoding='utf-8'))
    jobs=[('core-'+c['build']+'-'+str(c['seed']),['-vectorQA','-qaBuild',c['build'],'-seed',str(c['seed'])],'report') for c in prior['core']]
    jobs += [('full-variety',['-vectorQA','-qaBuild','full','-seed','1741','-qaFullRun'],'report'),('constellation',['-constellationReview'],'report')]
elif a.mode=='native':
    jobs=[('pinball',['-pinballReview'],'report'),('presentation',['-vectorQA','-qaBuild','ui','-qaHoldCheckpoint','-presentationReview'],'presentation'),('loadout',['-loadoutReview'],'loadout'),('mechanics',['-mechanicReview','-reviewCapture'],'mechanics')]
workers=1 if a.mode in ['confirm','native'] else 4
manifest={'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'mode':a.mode,'workers':workers,'jobs':[]};started=time.monotonic()
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();row={'name':name,'kind':kind}
    graphics=['-force-d3d11','-screen-fullscreen','0'] if a.mode=='native' else ['-batchmode','-nographics']
    cmd=[str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
    try:
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=900).returncode
        if kind=='report':row['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));row['passed']=row['report']['passed']
        elif kind=='journey':
            row['samples']=[json.loads(s) for s in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if s];row['passed']=len(row['samples'])==1 and row['samples'][0]['valid']
        else:
            log=(folder/'player.log').read_text(encoding='utf-8-sig');row['passed']=row['exitCode']==0 and 'InvalidOperationException' not in log
        row['passed'] &= row['exitCode']==0
    except Exception as e:row.update(passed=False,failure=repr(e))
    row['wallSeconds']=time.monotonic()-t;return row
with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=f.result();manifest['jobs'].append(row);manifest['wallSeconds']=time.monotonic()-started
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print(row['name'],row['passed'],round(row['wallSeconds'],1),row.get('failure',''),flush=True)
assert all(j['passed'] for j in manifest['jobs']),'Initial failures retained in results.json'
