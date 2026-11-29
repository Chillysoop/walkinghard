"""Validate one immutable player; four hidden workers, isolated profiles, raw evidence retained."""
import argparse, concurrent.futures, hashlib, json, shutil, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--regression-only',action='store_true');p.add_argument('--player',default='Build/Windows/WalkingHard.exe');a=p.parse_args()
player=Path(a.player).resolve();out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
root=Path(__file__).resolve().parents[2]
jobs=[('constellation',['-constellationReview'],'report'),('loadout',['-loadoutChecks'],'loadout'),('progression',['-progressionChecks'],'checks')]
prior=json.loads((root/'QA/build-readability/initial-validation.json').read_text(encoding='utf-8'))
jobs += [('core-'+c['build']+'-'+str(c['seed']),['-vectorQA','-seed',str(c['seed']),'-qaBuild',c['build']],'core') for c in prior['core']]
builds=['pinball','pinball-separated','freight','freight-piledriver','ballet','funnel','funnel-breach','cutcarry','close','shared-pressure','shared-conductor','shared-freight','shared-sustain']
builds += ['aug-'+m for m in ['FollowThrough','Focused','Echo','Afterfield','SplitPayload','Backwash','Discharge','Anchor','Flurry','PalmDrive','Crosscut','HookedEdge','Groundbreaker','Piledriver','BoreRounds','BreachLoad','Livewire']]
builds += ['compare-'+family+'-'+layout for family in ['fists','sword','hammer','guns'] for layout in ['paired','separate','same','single']]
builds += ['compare-fists-shared','compare-sword-2h','compare-hammer-2h','compare-guns-2h']
jobs += [('variety-'+b,['-vectorQA','-seed','1741','-qaBuild',b],'core') for b in builds]
jobs += [('full-variety',['-vectorQA','-seed','1741','-qaBuild','full','-qaFullRun'],'core')]
jobs += [('journey-'+pool,['-progressionReview','-seeds','1741','-journeyPolicy','sever','-pool',pool],'journey') for pool in ['fresh','legacy','unlocked']]
jobs += [(f'comparison-{seed}-{rank}',['-bladeBalance','-seed',str(seed),'-bladeRank',str(rank)],'report') for seed in [1741,4319] for rank in [1,3,5]]
if a.regression_only:jobs=[j for j in jobs if not j[0].startswith(('journey-','comparison-'))]
manifest={'regressionOnly':a.regression_only,'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'workers':4,'jobs':[]}
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();result={'name':name,'kind':kind,'passed':False};started=time.monotonic()
    args=[str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
    try:
        proc=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200)
        result.update(exitCode=proc.returncode,wallSeconds=time.monotonic()-started)
        if kind in ['report','core']:
            report=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));result['report']=report;result['passed']=proc.returncode==0 and report['passed']
            if kind=='core':result['passed'] &= report['mechanicAssertions']>=962
        elif kind=='journey':
            rows=[json.loads(s) for s in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if s];result['samples']=rows;result['passed']=proc.returncode==0 and len(rows)==1 and rows[0]['valid']
        elif kind=='checks':
            result['checks']=(folder/'checks.txt').read_text(encoding='utf-8');result['passed']=proc.returncode==0 and 'assertions passed' in result['checks']
        else:
            result['checks']=(player.parent/'LoadoutReview/model-checks.txt').read_text(encoding='utf-8');result['passed']=proc.returncode==0 and 'LOADOUT_REVIEW_SUCCESS' in (folder/'player.log').read_text(encoding='utf-8-sig')
    except Exception as ex:result['failure']=repr(ex)
    return result
with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        result=f.result();manifest['jobs'].append(result);(out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('PASS' if result['passed'] else 'FAIL',result['name'],flush=True)
assert all(j['passed'] for j in manifest['jobs']),'Initial failures retained in results.json'
print('All',len(jobs),'jobs passed.',flush=True)
