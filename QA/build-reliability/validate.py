"""Run the existing fifteen core fixtures plus progression checks on research build."""
import concurrent.futures, hashlib, json, subprocess, time
from pathlib import Path

root=Path(__file__).resolve().parents[2];out=root/'QA/build-reliability/regression';out.mkdir(parents=True,exist_ok=False)
player=root/'Build/Windows/WalkingHard.exe'
prior=json.loads((root/'QA/build-readability/initial-validation.json').read_text(encoding='utf-8'))
jobs=[('progression',['-progressionReview','-progressionChecks'])]+[(c['build']+'-'+str(c['seed']),['-vectorQA','-qaBuild',c['build'],'-seed',str(c['seed'])]) for c in prior['core']]
data={'assemblySha256':hashlib.sha256((player.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest(),'jobs':[]}
def run(job):
    name,flags=job;folder=out/name;folder.mkdir();started=time.monotonic();r={'name':name}
    try:
        r['exitCode']=subprocess.run([str(player),'-batchmode','-nographics',*flags,'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-qaOutput',str(folder/'report.json'),'-logFile',str(folder/'player.log')],creationflags=subprocess.CREATE_NO_WINDOW,timeout=180).returncode
        if name=='progression':r['checks']=(folder/'checks.txt').read_text(encoding='utf-8-sig');r['passed']=r['exitCode']==0 and 'assertions passed' in r['checks']
        else:r['report']=json.loads((folder/'report.json').read_text(encoding='utf-8-sig'));r['passed']=r['exitCode']==0 and r['report']['passed']
    except Exception as e:r['failure']=repr(e);r['passed']=False
    r['wallSeconds']=time.monotonic()-started;return r
with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
    for f in concurrent.futures.as_completed([pool.submit(run,j) for j in jobs]):
        r=f.result();data['jobs'].append(r);(out/'results.json').write_text(json.dumps(data,indent=2),encoding='utf-8');print(r['name'],r['passed'],flush=True)
assert all(r['passed'] for r in data['jobs']),'All initial failures remain in results.json'
