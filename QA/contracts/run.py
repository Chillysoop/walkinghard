"""Run isolated native Unity contract trials against one immutable staged player."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--out',required=True)
p.add_argument('--mode',choices=['checks','core','matrix','journeys','native','confirm'],default='checks')
p.add_argument('--seed',type=int,default=1741)
p.add_argument('--rank',type=int,default=1)
a=p.parse_args()
root=Path(__file__).resolve().parents[2]
player=root/'Build/Windows/WalkingHard.exe'
out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
if a.mode=='checks':
    jobs=[('contracts',['-contractReview'],'report'),('tutorial',['-tutorialChecks'],'log'),('formations',['-formationReview'],'report')]
elif a.mode=='core':
    jobs=[(f'core-{seed}-{rank}',['-coreBalance','-seed',str(seed),'-trialRank',str(rank)],'report') for seed in [1741,4319] for rank in [1,3,5]]
elif a.mode=='matrix':
    jobs=[(f'contracts-{seed}-{rank}',['-contractReview','-contractBalance','-seed',str(seed),'-trialRank',str(rank)],'report') for seed in [1741,4319] for rank in [1,3]]
elif a.mode=='confirm':
    jobs=[(f'core-{a.seed}-{a.rank}-repeat-{i}',['-coreBalance','-seed',str(a.seed),'-trialRank',str(a.rank)],'report') for i in range(3)]
elif a.mode=='journeys':
    jobs=[(f'journey-{contract}-{policy}', ['-progressionReview','-seeds','1741','-pool','unlocked','-journeyPolicy',policy]+([] if contract=='standard' else ['-contract',contract]),'journey') for contract in ['standard','rush','freight','cargo'] for policy in ['pinball','gun']]
else:
    jobs=[('tutorial',['-tutorialReview'],'log'),('contracts',['-contractReview'],'report'),('loadout',['-loadoutReview'],'loadout')]
workers=1 if a.mode in ['native','confirm'] else 4
assembly=player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll'
sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
manifest={'assemblySha256':sha,'mode':a.mode,'workers':workers,'jobs':[]}
started=time.monotonic()
def run(job):
    name,flags,kind=job
    folder=out/name;folder.mkdir();t=time.monotonic()
    graphics=['-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720'] if a.mode=='native' else ['-batchmode','-nographics']
    cmd=[str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
    row={'name':name,'flags':flags,'kind':kind,'passed':False}
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest()==sha,'Player changed during batch'
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=900).returncode
        if kind=='report':
            row['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'))
            row['passed']=row['report']['passed']
        elif kind=='journey':
            row['samples']=[json.loads(s) for s in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if s]
            row['passed']=len(row['samples'])==1 and row['samples'][0]['valid']
        else:
            log=(folder/'player.log').read_text(encoding='utf-8-sig')
            row['passed']=('LOADOUT_REVIEW_SUCCESS' if kind=='loadout' else 'TUTORIAL_REVIEW_SUCCESS') in log
        row['passed'] &= row['exitCode']==0
    except Exception as e:
        row['failure']=repr(e)
    row['wallSeconds']=time.monotonic()-t
    return row
with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
    for future in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=future.result();manifest['jobs'].append(row);manifest['wallSeconds']=time.monotonic()-started
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        print(row['name'],row['passed'],round(row['wallSeconds'],1),row.get('failure',''),flush=True)
assert all(j['passed'] for j in manifest['jobs']),'Initial failures retained in results.json'
