from pathlib import Path
import json, zipfile, shutil, hashlib
root=Path(__file__).resolve().parent
repo=root.parents[1]
assembly=repo/'Build/Windows/WalkingHard_Data/Managed/Assembly-CSharp.dll'
sha=hashlib.sha256(assembly.read_bytes()).hexdigest()
acceptance={'version':'0.13.2','assemblySha256':sha,'suites':[]}
for directory in sorted(root.glob('work-*')):
    if not directory.is_dir() or directory.name.endswith('profile'):continue
    for path in sorted(directory.rglob('*.json')):
        if 'profile' in path.parts or path.name not in ['report.json','results.json','qa.json','manifest.json']:continue
        if path.name=='results.json':
            d=json.loads(path.read_text(encoding='utf-8-sig'))
            acceptance['suites'].append({'path':str(path.relative_to(root)).replace('\\','/'),'assemblySha256':d.get('assemblySha256'),'jobs':len(d.get('jobs',d.get('batches',[]))),'passedJobs':sum(j.get('passed',j.get('report',{}).get('passed',False)) for j in d.get('jobs',d.get('batches',[])))})
with zipfile.ZipFile(root/'evidence.zip','w',zipfile.ZIP_DEFLATED,compresslevel=9) as z:
    for directory in sorted(root.glob('work-*')):
        if not directory.is_dir() or directory.name.endswith('profile'):continue
        for path in sorted(directory.rglob('*')):
            if path.is_file() and path.suffix in ['.json','.jsonl','.txt','.log'] and 'profile' not in path.parts:
                z.write(path,str(path.relative_to(root)))
shots=root/'screenshots';shots.mkdir(exist_ok=True)
for stem in ['menu-1280','cargo-1280','tap-1280','fusion-before-1280','fusion-after-1280','failure-1920','workbench-2560','lanes-1920','cargo-2560']:
    path=root/'work-native-release/expansion'/(stem+'.png')
    if path.exists():shutil.copy2(path,shots/path.name)
acceptance['assemblyEquivalence']=json.loads((root/'assembly-equivalence.json').read_text(encoding='utf-8-sig'))
acceptance['progressionCollectorCorrection']=json.loads((root/'progression-collector-correction.json').read_text(encoding='utf-8-sig'))
acceptance['eventResume']=json.loads((root/'work-event-resume/report.json').read_text(encoding='utf-8-sig'))
(root/'acceptance.json').write_text(json.dumps(acceptance,indent=2),encoding='utf-8')
print('Evidence bytes:',(root/'evidence.zip').stat().st_size,'curated screenshots:',len(list(shots.glob('*.png'))))
