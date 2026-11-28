"""Validate one immutable staging player with at most four hidden processes."""
import argparse,concurrent.futures,hashlib,json,shutil,subprocess,time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--player',default='Build/Windows/WalkingHard.exe');p.add_argument('--out',required=True);a=p.parse_args()
player=Path(a.player).resolve();out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
root=Path(__file__).resolve().parents[2]
fingerprint=hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest()
jobs=[('formation-mechanics',['-formationReview'],'report'),('district-mechanics',['-districtReview'],'report'),('progression-checks',['-progressionChecks'],'checks'),('loadout-checks',['-loadoutChecks'],'loadout')]
jobs += [('journey-'+pool,['-progressionReview','-seeds','1741','-journeyPolicy','storm','-pool',pool],'journey') for pool in ['fresh','legacy','unlocked']]
jobs += [(f'{variant}-{seed}',['-formationReview','-formationBalance','-formationVariant',variant,'-seed',str(seed)],'report') for seed in [1741,4319] for variant in ['baseline','candidate']]
prior=json.loads((root/'QA/build-readability/initial-validation.json').read_text(encoding='utf-8'))
jobs += [('core-'+c['build']+'-'+str(c['seed']),['-vectorQA','-seed',str(c['seed']),'-qaBuild',c['build']],'core') for c in prior['core']]
jobs += [('district-balance',['-districtReview','-districtBalance'],'report')]
manifest={'assemblySha256':fingerprint,'workers':4,'jobs':[]}

def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir()
    args=[str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
    started=time.monotonic();result={'name':name,'kind':kind,'passed':False}
    try:
        proc=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200)
        result.update(exitCode=proc.returncode,wallSeconds=time.monotonic()-started)
        if kind in ['report','core']:
            report=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));result['report']=report
            result['passed']=proc.returncode==0 and report['passed']
            if kind=='core':result['passed'] &= report['mechanicAssertions']>=962
        elif kind=='journey':
            report=[json.loads(line) for line in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if line]
            result['samples']=report;result['passed']=proc.returncode==0 and len(report)==1 and report[0]['valid']
        elif kind=='checks':
            result['checks']=(folder/'checks.txt').read_text(encoding='utf-8');result['passed']=proc.returncode==0 and result['checks'].startswith('140 assertions passed')
        else:
            log=(folder/'player.log').read_text(encoding='utf-8-sig');result['passed']=proc.returncode==0 and 'LOADOUT_REVIEW_SUCCESS' in log
            shutil.copyfile(player.parent/'LoadoutReview/model-checks.txt',folder/'checks.txt')
            result['checks']=(folder/'checks.txt').read_text(encoding='utf-8')
    except Exception as e:result['failure']=repr(e)
    return result

with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
    futures=[pool.submit(run,job) for job in jobs]
    for f in concurrent.futures.as_completed(futures):
        result=f.result();manifest['jobs'].append(result)
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        print(('PASS' if result['passed'] else 'FAIL'),result['name'],flush=True)
assert len(manifest['jobs'])==len(jobs) and all(j['passed'] for j in manifest['jobs']),'Validation failures retained in results.json'
print('All validation jobs passed.',flush=True)
