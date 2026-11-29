"""Matched Full PhysX reviews with immutable players and isolated profiles."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--out',required=True)
p.add_argument('--mode',choices=['reroll','pilot','deadeye','cargo','tap','checks','regression','confirm'],required=True)
p.add_argument('--player');p.add_argument('--workers',type=int,default=4)
a=p.parse_args();root=Path(__file__).resolve().parents[2]
player=Path(a.player).resolve() if a.player else root/'Build/Windows/WalkingHard.exe'
out=Path(a.out).resolve();out.mkdir(exist_ok=False,parents=True)
flags=['-floodBalanceReview'];jobs=[]
if a.mode=='reroll':
    jobs=[(f'{policy}-{seed}-{repeat}',['-vectorQA','-qaBuild','reroll','-seed',str(seed)]+(['-qaSmartReroll'] if policy=='projected' else []),'qa')
          for seed in [1741,4319] for repeat in range(2) for policy in ['scripted','projected']]
elif a.mode=='regression':
    core=[('sequence',1741),('sequence',4319)]+[(s,1741) for s in ['sword','hammer','rifle','twin','tempest','manual','reroll','half','fast','armor','quick','armed','reload']]
    varieties=['pinball','pinball-separated','freight','freight-piledriver','ballet','funnel','funnel-breach','cutcarry','close','shared-pressure','shared-conductor','shared-freight','shared-sustain']
    varieties+=['aug-'+s for s in ['FollowThrough','Focused','Echo','Afterfield','SplitPayload','Backwash','Discharge','Anchor','Flurry','PalmDrive','Crosscut','HookedEdge','Groundbreaker','Piledriver','BoreRounds','BreachLoad','Livewire']]
    varieties+=['compare-'+f+'-'+s for f in ['fists','sword','hammer','guns'] for s in ['paired','separate','same','single']]
    varieties+=['compare-fists-shared','compare-sword-2h','compare-hammer-2h','compare-guns-2h']
    jobs=[(f'core-{b}-{s}',['-vectorQA','-qaBuild',b,'-seed',str(s)]+(['-qaSmartReroll'] if b=='reroll' else []),'qa') for b,s in core]
    jobs += [(f'variety-{b}',['-vectorQA','-qaBuild',b,'-seed','1741'],'qa') for b in varieties]+[('full',['-vectorQA','-qaBuild','full','-qaFullRun','-seed','1741'],'qa')]
elif a.mode=='deadeye':
    jobs=[(f'deadeye-{seed}-r{rank}',flags+['-balanceMode','deadeye','-seed',str(seed),'-trialRank',str(rank)],'report')
          for seed in [1741,4319,7013,9091] for rank in [1,3]]
elif a.mode=='confirm':
    jobs=[(f'confirm-{seed}',flags+['-balanceMode','deadeye','-seed',str(seed),'-trialRank','1'],'report') for seed in [1741,4319]]
elif a.mode in ['cargo','tap']:
    for source in sorted((root/'QA/floodworks-district/work-middle-checkpoints').glob('*.json')):
        policy,seed,_=source.stem.split('-')
        jobs.append((source.stem,flags+['-balanceMode',a.mode,'-source',str(source),'-seed',seed,'-journeyPolicy',policy],'report'))
    if not jobs:raise SystemExit('Extract frozen middle checkpoints from v0.14 evidence first')
elif a.mode=='checks':
    jobs=[('events',['-districtEventReview'],'report'),('event-economy',['-districtEventReview','-eventEconomy'],'report'),
          ('district',['-floodDistrictReview'],'report')]
else:jobs=[('pilot',flags+['-balanceMode','deadeye','-seed','1741','-trialRank','1','-pilot'],'report')]
assembly=player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll';sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
manifest={'assemblySha256':sha,'player':str(player),'mode':a.mode,'workers':a.workers,'jobs':[]};start=time.monotonic()
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();row={'name':name,'flags':flags,'passed':False}
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest()==sha,'Player changed'
        args=[str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
        row['exitCode']=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1500).returncode
        r=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));row['passed']=r['passed'] and row['exitCode']==0
        row['failure']=r.get('failure','');row['result']=r.get('result','');row['cases']=len(r.get('cases',[]))
    except Exception as e:row['failure']=repr(e)
    row['wallSeconds']=round(time.monotonic()-t,2);return row
with concurrent.futures.ThreadPoolExecutor(max_workers=a.workers) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=f.result();manifest['jobs'].append(row);manifest['wallSeconds']=round(time.monotonic()-start,2)
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print(row,flush=True)
raise SystemExit(0 if all(j['passed'] for j in manifest['jobs']) else 1)
