"""Immutable-player Full PhysX comparisons; profiles stay isolated from the player."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path
p=argparse.ArgumentParser()
p.add_argument('--out',required=True)
p.add_argument('--mode',choices=['pilot','checks','balance','natural','native','native-regression','regression'],default='checks')
p.add_argument('--workers',type=int,default=4)
a=p.parse_args(); root=Path(__file__).resolve().parents[2]; player=root/'Build/Windows/WalkingHard.exe'
out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
exp=['-floodExpansionReview']
if a.mode=='pilot': jobs=[('expansion',exp,'report')]
elif a.mode=='checks':
    jobs=[('expansion',exp,'report'),('economy',exp+['-floodMode','economy'],'report'),('sluicekeeper',['-sluicekeeperReview'],'report'),('course',['-floodworksReview'],'report'),('formations',['-formationReview'],'report'),('districts',['-districtReview'],'report'),('district-balance',['-districtReview','-districtBalance'],'report'),('events',['-districtEventReview'],'report'),('event-economy',['-districtEventReview','-eventEconomy'],'report'),('progression',['-progressionReview','-progressionChecks'],'progression'),('loadout',['-loadoutChecks'],'loadout'),('tutorial',['-tutorialChecks'],'tutorial')]
elif a.mode=='balance':
    jobs=[(f'fixed-{seed}-{rank}',exp+['-floodMode','balance','-seed',str(seed),'-trialRank',str(rank)],'report') for seed in [1741,4319,7013,9091] for rank in [1,3]]
elif a.mode=='natural':
    jobs=[(f'natural-{policy}-{seed}',exp+['-floodMode','natural','-seed',str(seed),'-journeyPolicy',policy,'-pool','unlocked'],'report') for seed in [1741,4319] for policy in ['sever','pinball','gun','siphon','close']]
elif a.mode=='native': jobs=[('expansion',exp,'report')]
elif a.mode=='native-regression':jobs=[('formations',['-formationReview'],'report'),('districts',['-districtReview'],'report'),('events',['-districtEventReview'],'report'),('loadout',['-loadoutReview'],'loadout'),('tutorial',['-tutorialReview'],'tutorial')]
else:
    core=[('sequence',1741),('sequence',4319)]+[(s,1741) for s in ['sword','hammer','rifle','twin','tempest','manual','reroll','half','fast','armor','quick','armed','reload']]
    varieties=['pinball','pinball-separated','freight','freight-piledriver','ballet','funnel','funnel-breach','cutcarry','close','shared-pressure','shared-conductor','shared-freight','shared-sustain']
    varieties+=['aug-'+s for s in ['FollowThrough','Focused','Echo','Afterfield','SplitPayload','Backwash','Discharge','Anchor','Flurry','PalmDrive','Crosscut','HookedEdge','Groundbreaker','Piledriver','BoreRounds','BreachLoad','Livewire']]
    varieties+=['compare-'+f+'-'+s for f in ['fists','sword','hammer','guns'] for s in ['paired','separate','same','single']]
    varieties+=['compare-fists-shared','compare-sword-2h','compare-hammer-2h','compare-guns-2h']
    jobs=[(f'core-{b}-{s}',['-vectorQA','-qaBuild',b,'-seed',str(s)],'qa') for b,s in core]+[(f'variety-{b}',['-vectorQA','-qaBuild',b,'-seed','1741'],'qa') for b in varieties]+[('full',['-vectorQA','-qaBuild','full','-qaFullRun','-seed','1741'],'qa')]
workers=1 if a.mode.startswith('native') else a.workers
assembly=player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll'; sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
manifest={'assemblySha256':sha,'mode':a.mode,'workers':workers,'jobs':[]};started=time.monotonic()
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();row={'name':name,'flags':flags,'kind':kind,'passed':False}
    graphics=['-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720'] if a.mode.startswith('native') else ['-batchmode','-nographics']
    cmd=[str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'qa.json'),'-logFile',str(folder/'player.log')]
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest()==sha,'Player changed during batch'
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1500).returncode
        if kind in ['report','qa']:
            row['report']=json.loads((folder/('qa.json' if kind=='qa' else 'report.json')).read_text(encoding='utf-8-sig'));row['passed']=row['report']['passed']
        else:
            log=(folder/'player.log').read_text(encoding='utf-8-sig');row['passed']=('LOADOUT_REVIEW_SUCCESS' if kind=='loadout' else 'PROGRESSION_CHECKS 163 passed' if kind=='progression' else 'TUTORIAL_REVIEW_SUCCESS') in log
        row['passed'] &= row['exitCode']==0
    except Exception as e:row['failure']=repr(e)
    row['wallSeconds']=time.monotonic()-t;return row
with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=f.result();manifest['jobs'].append(row);manifest['wallSeconds']=time.monotonic()-started
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        print(row['name'],row['passed'],round(row['wallSeconds'],1),row.get('failure',''),flush=True)
print('FINISHED',sum(j['passed'] for j in manifest['jobs']),'/',len(jobs),flush=True)
