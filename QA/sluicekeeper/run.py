"""Run isolated Unity Sluicekeeper/Floodworks trials against one immutable staged player."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--out',required=True)
p.add_argument('--mode',choices=['checks','boss','orders','regional','native','native-regression'],default='checks')
p.add_argument('--seed',type=int,default=1741)
p.add_argument('--rank',type=int,default=1)
a=p.parse_args()
root=Path(__file__).resolve().parents[2]
player=root/'Build/Windows/WalkingHard.exe'
out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
if a.mode=='checks':
    jobs=[('sluicekeeper',['-sluicekeeperReview'],'report'),('floodworks',['-floodworksReview'],'report'),('tutorial',['-tutorialChecks'],'log')]
elif a.mode=='boss':
    jobs=[(f'boss-{seed}-{rank}',['-sluicekeeperReview','-sluiceBalance','-seed',str(seed),'-trialRank',str(rank)],'report') for seed in [1741,4319,7013,9091] for rank in [1,3]]
elif a.mode=='orders':
    jobs=[(f'orders-{seed}-{rank}',['-sluicekeeperReview','-deadeyeOrders','-seed',str(seed),'-trialRank',str(rank)],'report') for seed in [1741,4319,7013,9091,11317,15031,19001,23003,27011,31013] for rank in [1,3]]
elif a.mode=='regional':
    jobs=[('districts',['-districtReview'],'report'),('district-balance',['-districtReview','-districtBalance'],'report'),('ordinary-journey',['-progressionReview','-seeds','1741','-pool','unlocked','-journeyPolicy','gun'],'journey')]
elif a.mode=='native':
    jobs=[('sluicekeeper',['-sluicekeeperReview'],'report')]
else:
    jobs=[('tutorial',['-tutorialReview'],'log'),('loadout',['-loadoutReview'],'loadout'),('districts',['-districtReview'],'report'),('combat-feel',['-combatFeelReview'],'report')]
workers=1 if a.mode.startswith('native') else 4
assembly=player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll'
sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
manifest={'assemblySha256':sha,'mode':a.mode,'workers':workers,'jobs':[]}
started=time.monotonic()
def run(job):
    name,flags,kind=job
    folder=out/name;folder.mkdir();t=time.monotonic()
    graphics=['-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720'] if a.mode.startswith('native') else ['-batchmode','-nographics']
    cmd=[str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
    row={'name':name,'flags':flags,'kind':kind,'passed':False}
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest()==sha,'Player changed during batch'
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200).returncode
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
