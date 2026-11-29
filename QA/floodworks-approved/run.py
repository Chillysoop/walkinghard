"""Final integration checks for approved Cargo offers and the Deadeye preset."""
import argparse, concurrent.futures, hashlib, json, shutil, subprocess, time
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--mode',choices=['pilot','checks','native'],default='checks');p.add_argument('--workers',type=int,default=4)
a=p.parse_args();root=Path(__file__).resolve().parents[2];player=root/'Build/Windows/WalkingHard.exe';out=Path(a.out).resolve();out.mkdir(exist_ok=False,parents=True)
if a.mode=='pilot':jobs=[('approved',['-floodApprovedReview'],'report')]
elif a.mode=='native':jobs=[('approved',['-floodApprovedReview'],'report'),('events',['-districtEventReview'],'report')]
else:
    core=[('sequence',1741),('sequence',4319)]+[(s,1741) for s in ['sword','hammer','rifle','twin','tempest','manual','reroll','half','fast','armor','quick','armed','reload']]
    varieties=['pinball','pinball-separated','freight','freight-piledriver','ballet','funnel','funnel-breach','cutcarry','close','shared-pressure','shared-conductor','shared-freight','shared-sustain']
    varieties+=['aug-'+s for s in ['FollowThrough','Focused','Echo','Afterfield','SplitPayload','Backwash','Discharge','Anchor','Flurry','PalmDrive','Crosscut','HookedEdge','Groundbreaker','Piledriver','BoreRounds','BreachLoad','Livewire']]
    varieties+=['compare-'+f+'-'+s for f in ['fists','sword','hammer','guns'] for s in ['paired','separate','same','single']]
    varieties+=['compare-fists-shared','compare-sword-2h','compare-hammer-2h','compare-guns-2h']
    jobs=[(f'core-{b}-{s}',['-vectorQA','-qaBuild',b,'-seed',str(s)]+(['-qaSmartReroll'] if b=='reroll' else []),'qa') for b,s in core]
    jobs += [(f'variety-{b}',['-vectorQA','-qaBuild',b,'-seed','1741'],'qa') for b in varieties]+[('full',['-vectorQA','-qaBuild','full','-qaFullRun','-seed','1741'],'qa')]
    checks=[('approved',['-floodApprovedReview'],'report'),('events',['-districtEventReview'],'report'),('economy',['-districtEventReview','-eventEconomy'],'report'),('events-resume',['-districtEventReview','-eventResumeOnly'],'report'),('district',['-floodDistrictReview'],'report'),('course-1741',['-floodworksReview','-floodworksCourse','-seed','1741','-trialRank','3'],'report'),('course-4319',['-floodworksReview','-floodworksCourse','-seed','4319','-trialRank','3'],'report'),('bosses',['-sluicekeeperReview','-sluiceBalance','-trialRank','3'],'report')]
    journeys=[('journey-'+policy,['-floodDistrictReview','-riverMode','journey','-seed',str(seed),'-journeyPolicy',policy,'-middleDistrict','2','-pool','unlocked'],'report') for policy,seed in [('gun',1741),('sever',4319)]]
    jobs=journeys+checks+jobs
assembly=player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll';sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
if a.mode=='native':a.workers=1
manifest={'assemblySha256':sha,'player':str(player),'mode':a.mode,'workers':a.workers,'jobs':[]};start=time.monotonic()
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();row={'name':name,'flags':flags,'passed':False}
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest()==sha,'Player changed'
        if name=='events-resume':shutil.copytree(root/'QA/floodworks-district/work-legacy-profile',folder/'profile')
        graphics=['-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720'] if a.mode=='native' else ['-batchmode','-nographics']
        args=[str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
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
