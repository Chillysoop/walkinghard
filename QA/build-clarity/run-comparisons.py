"""Same-binary Full PhysX comparisons; four hidden workers and isolated saves."""
import argparse, concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--checks-only',action='store_true');p.add_argument('--audit-only',action='store_true');a=p.parse_args()
root=Path(__file__).resolve().parents[2];player=root/'Build/Windows/WalkingHard.exe';out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
jobs=[('loadout',['-loadoutChecks'],'loadout'),('progression',['-progressionReview','-progressionChecks'],'checks')]
if not a.checks_only and not a.audit_only:
    jobs=[]
    for seed in [1741,4319]:
        for rank in [1,3,5]:
            cases=[]
            for name,weapons,sequence in [
                ('paired-katana',['windkatana','windkatana'],['GravityWell','basic0','basic1','CrescentDraw','PetalFlurry']),
                ('separated-katana',['windkatana','windkatana'],['GravityWell','basic0','CrescentDraw','basic1','PetalFlurry']),
                ('greatsword',['greatsword',''],['GravityWell','basic0','basic1','CrescentDraw','PetalFlurry']),
                ('paired-edge',['sword','sword'],['GravityWell','basic0','basic1','CrescentDraw','PetalFlurry'])]:
                cases.append(dict(id=name,context='same support kit; normal health; unaugmented; full ultimate countdown',seed=seed,rank=rank,baseRank=rank,weapons=weapons,sequence=sequence,abilities=['GravityWell','CrescentDraw','PetalFlurry'],helmet='surveyor',armor='duelist',boots='treads',rig='bladedancer',ultimate='thousandcuts'))
            path=out/f'cases-{seed}-{rank}.json';path.write_text(json.dumps({'cases':cases},indent=2),encoding='utf-8')
            jobs.append((f'boss-{seed}-{rank}',['-districtReview','-districtBalance','-districtCases',str(path)],'report'))
    for seed,pool in [(1741,'fresh'),(1741,'legacy'),(1741,'unlocked'),(4319,'unlocked')]:
        for original in [True,False]:
            flags=['-progressionReview','-seeds',str(seed),'-journeyPolicy','sever','-pool',pool]
            if original:flags+=['-originalBladeDraft']
            jobs.append((f'journey-{seed}-{pool}-'+('old' if original else 'new'),flags,'journey'))
    for smart in [False,True]:
        jobs.append(('reroll-'+('smart' if smart else 'scripted'),['-vectorQA','-seed','1741','-qaBuild','reroll']+(['-qaSmartReroll'] if smart else []),'core'))
if a.audit_only:
    jobs=[('loot-'+('old' if old else 'new'),['-progressionReview','-lootPoolAudit','-auditSeeds','64','-auditPool','unlocked','-auditPolicy','sever']+(['-originalBladeDraft'] if old else []),'loot') for old in [True,False]]
manifest={'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'workers':4,'jobs':[]}
def run(job):
    name,flags,kind=job;folder=out/name;folder.mkdir();t=time.monotonic();result=dict(name=name,kind=kind)
    args=[str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')]
    try:
        code=subprocess.run(args,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200).returncode
        result.update(exitCode=code,wallSeconds=time.monotonic()-t)
        if kind in ['core','report']:result['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'))
        if kind=='journey':result['samples']=[json.loads(s) for s in (folder/'samples.jsonl').read_text(encoding='utf-8-sig').splitlines() if s]
        if kind=='loot':result['samples']=[json.loads(s) for s in (folder/'loot-traces.jsonl').read_text(encoding='utf-8-sig').splitlines() if s]
        if kind=='checks':result['checks']=(folder/'checks.txt').read_text(encoding='utf-8-sig')
        if kind=='loadout':result['checks']=(player.parent/'LoadoutReview/model-checks.txt').read_text(encoding='utf-8-sig')
    except Exception as e:result['failure']=repr(e)
    return result
with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        row=f.result();manifest['jobs'].append(row);(out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print(row['name'],'exit',row.get('exitCode'),row.get('failure',''),flush=True)
# Preserve ordinary defeats and combat timeouts as outcomes, never delete or relabel them.
def valid_execution(row):
    if 'failure' in row:return False
    if row['name']=='reroll-scripted' and row.get('exitCode')==2:
        r=row.get('report',{})
        return r.get('result')=='Defeated' and all(r.get(k) for k in ['draftChecks','modelChecks','manualChecks']) and r.get('orderErrors')==0 and r.get('visibleSpawns')==0 and r.get('mechanicAssertions',0)>=973
    if row.get('exitCode')!=0:return False
    if row['kind'] in ['report','core']:return row['report']['passed']
    if row['kind']=='journey':return len(row['samples'])==1 and row['samples'][0]['valid']
    if row['kind']=='loot':return len(row['samples'])==64
    return bool(row.get('checks'))
assert all(valid_execution(r) for r in manifest['jobs']),'Unexpected execution failures retained in results.json'
print('Finished',len(manifest['jobs']),'jobs; inspect results.json.',flush=True)
