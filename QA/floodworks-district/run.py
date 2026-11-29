"""Isolated native-engine checks; preserves failures and pins the player assembly."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p = argparse.ArgumentParser()
p.add_argument('--out', required=True)
p.add_argument('--mode', choices=['pilot','checks','journey','balance','risk','native','native-regression'], default='checks')
p.add_argument('--workers', type=int, default=4)
a = p.parse_args()
root = Path(__file__).resolve().parents[2]
player = root/'Build/Windows/WalkingHard.exe'
out = Path(a.out).resolve(); out.mkdir(parents=True, exist_ok=False)
river = ['-floodDistrictReview']
if a.mode == 'pilot':
    jobs = [('district', river, 'report')]
elif a.mode == 'checks':
    jobs = [('district', river, 'report'), ('sluice', ['-sluicekeeperReview'], 'report'),
            ('formations', ['-formationReview'], 'report'), ('champions', ['-championReview'], 'report'),
            ('bosses', ['-districtReview'], 'report'), ('events', ['-districtEventReview'], 'report'),
            ('event-economy', ['-districtEventReview','-eventEconomy'], 'report'),
            ('progression', ['-progressionReview','-progressionChecks'], 'progression'),
            ('loadout', ['-loadoutChecks'], 'loadout'), ('tutorial', ['-tutorialChecks'], 'tutorial')]
elif a.mode == 'journey':
    jobs = [(f'{policy}-{seed}-district{district}', river+['-riverMode','journey','-seed',str(seed),
             '-journeyPolicy',policy,'-middleDistrict',str(district),'-pool','unlocked']+
             (['-riskComparison'] if district == 2 else []), 'report')
            for seed in [1741,4319] for policy in ['gun','sever','pinball','siphon'] for district in [1,2]]
elif a.mode == 'risk':
    snapshots=sorted((root/'QA/floodworks-district/work-middle-checkpoints').glob('*.json'))
    if not snapshots: raise SystemExit('No ordinary middle-act snapshots captured')
    jobs=[]
    for source in snapshots:
        policy,seed,_=source.stem.split('-')
        jobs.append((source.stem,river+['-riverMode','risk','-riskSource',str(source),'-seed',seed,
                     '-journeyPolicy',policy,'-middleDistrict','2','-pool','unlocked'],'report'))
elif a.mode == 'balance':
    jobs = [(f'river-{seed}-rank{rank}', river+['-riverMode','balance','-seed',str(seed),'-trialRank',str(rank)], 'report')
            for seed in [1741,4319] for rank in [1,3]]
    jobs += [('boss-balance',['-districtReview','-districtBalance'],'report'),
             ('champion-balance',['-championReview','-championBalance'],'report')]
elif a.mode == 'native':
    jobs = [('district', river+['-nativeSource',str(root/'QA/floodworks-district/work-middle-checkpoints/pinball-1741-district2.json')], 'report')]
else:
    jobs = [(name,[flag],'report') for name,flag in [('formations','-formationReview'),
             ('champions','-championReview'),('bosses','-districtReview'),('events','-districtEventReview')]]

assembly = player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll'
sha = hashlib.sha256(assembly.read_bytes()).hexdigest()
workers = 1 if a.mode.startswith('native') else a.workers
manifest = {'assemblySha256':sha, 'mode':a.mode, 'workers':workers, 'jobs':[]}
start = time.monotonic()
def run(job):
    name,flags,kind = job; folder = out/name; folder.mkdir(); begin=time.monotonic()
    row = {'name':name,'flags':flags,'kind':kind,'passed':False}
    graphics = ['-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720'] if a.mode.startswith('native') else ['-batchmode','-nographics']
    try:
        assert hashlib.sha256(assembly.read_bytes()).hexdigest() == sha, 'Player changed during batch'
        cmd = [str(player),*graphics,*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
        row['exitCode'] = subprocess.run(cmd, creationflags=subprocess.CREATE_NO_WINDOW, timeout=1800).returncode
        if kind == 'report':
            report=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'))
            row.update(passed=report.get('passed',False),assertions=report.get('assertions',0),failure=report.get('failure'),runs=len(report.get('runs',report.get('cases',[]))))
        else:
            log=(folder/'player.log').read_text(encoding='utf-8-sig')
            row['passed']= {'loadout':'LOADOUT_REVIEW_SUCCESS','tutorial':'TUTORIAL_REVIEW_SUCCESS','progression':'PROGRESSION_CHECKS 163 passed'}[kind] in log
        row['passed'] &= row['exitCode'] == 0
    except Exception as exc:
        row['failure']=repr(exc)
    row['wallSeconds']=round(time.monotonic()-begin,2)
    return row
with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
    for future in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=future.result(); manifest['jobs'].append(row); manifest['wallSeconds']=round(time.monotonic()-start,2)
        (out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
        print(row['name'],row['passed'],row['wallSeconds'],row.get('failure') or '',flush=True)
print('FINISHED',sum(j['passed'] for j in manifest['jobs']),'/',len(jobs),flush=True)
raise SystemExit(0 if all(j['passed'] for j in manifest['jobs']) else 1)
