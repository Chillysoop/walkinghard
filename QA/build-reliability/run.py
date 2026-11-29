"""Research-only offer audit and checkpoint replay. Four hidden Unity workers."""
import argparse, concurrent.futures, gzip, hashlib, itertools, json, shutil, subprocess, time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--out',required=True);p.add_argument('--pilot',action='store_true');p.add_argument('--guarded-only',action='store_true');a=p.parse_args()
root=Path(__file__).resolve().parents[2];player=root/'Build/Windows/WalkingHard.exe';out=Path(a.out).resolve();out.mkdir(parents=True,exist_ok=False)
fixture=root/'QA/build-reliability/fixture';jobs=[('checks',['-reliabilityMode','checks'],'checks')]
if not a.pilot:
    for variant in (['baseline','guarded'] if a.guarded_only else ['baseline','once','twice']):
        for chunk in range(4):
            jobs.append((f'draft-{variant}-{chunk}',['-reliabilityMode','draft','-auditStart',str(94000+chunk*32),'-auditSeeds','32','-supportVariant',variant],'draft'))
    for pool,policy in ([] if a.guarded_only else [('fresh','sever'),('unlocked','gun')]):
        for variant in ['baseline','twice']:
            jobs.append((f'control-{pool}-{policy}-{variant}',['-reliabilityMode','draft','-auditStart','95000','-auditSeeds','16','-supportVariant',variant,'-auditPool',pool,'-auditPolicy',policy],'draft'))
factors=[] if a.guarded_only else [('PetalFlurry','siphonblade','original','saved')] if a.pilot else list(itertools.product(['PetalFlurry','Breaker'],['siphonblade','fists'],['original','first'],['saved','full']))
for ability,weapon,order,hp in factors:
    jobs.append((f'defense-{ability}-{weapon}-{order}-{hp}',['-reliabilityMode','defense','-defenseAbility',ability,'-defenseWeapon',weapon,'-defenseOrder',order,'-defenseHealth',hp],'defense'))
if not a.pilot and not a.guarded_only:
    jobs.append(('defense-baseline-repeat',['-reliabilityMode','defense'],'defense'))
if a.guarded_only:
    for support,hp in itertools.product(['baseline','harvest','reaping-first','drain-common','drain-rare'],['saved','full']):
        jobs.append((f'support-{support}-{hp}',['-reliabilityMode','defense','-defenseSupport',support,'-defenseHealth',hp],'defense'))
manifest={'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'fixtureSha256':hashlib.sha256(gzip.decompress((fixture/'checkpoint.json.gz').read_bytes())).hexdigest(),'workers':4,'jobs':[]}
def run(job):
    name,flags,kind=job;folder=out/name;profile=folder/'profile';profile.mkdir(parents=True);row={'name':name,'kind':kind};started=time.monotonic()
    if kind=='defense':
        (profile/'checkpoint.json').write_bytes(gzip.decompress((fixture/'checkpoint.json.gz').read_bytes()));shutil.copy2(fixture/'office.json',profile/'office.json')
    cmd=[str(player),'-batchmode','-nographics','-progressionReview','-buildReliabilityReview',*flags,'-saveDirectory',str(profile),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
    try:
        row['exitCode']=subprocess.run(cmd,creationflags=subprocess.CREATE_NO_WINDOW,timeout=300).returncode
        if kind=='defense':row['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));row['valid']=row['report']['valid']
        if kind=='draft':
            row['samples']=[json.loads(s) for s in (folder/'drafts.jsonl').read_text(encoding='utf-8-sig').splitlines() if s];row['valid']=len(row['samples'])==(16 if name.startswith('control') else 32)
        if kind=='checks':row['checks']=(folder/'checks.txt').read_text(encoding='utf-8-sig');row['valid']='assertions passed' in row['checks']
    except Exception as e:row['failure']=repr(e);row['valid']=False
    row['wallSeconds']=time.monotonic()-started;return row
with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
    for future in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        r=future.result();manifest['jobs'].append(r);(out/'results.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print(r['name'],r.get('exitCode'),r.get('failure',''),flush=True)
assert all(r['valid'] and r['exitCode']==0 for r in manifest['jobs']),'Failures retained in results.json'
print('Finished',len(jobs),'jobs; losses remain valid outcomes.',flush=True)
