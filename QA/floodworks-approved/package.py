"""Summarize completed integration checks and package their evidence."""
import hashlib,json,shutil,zipfile
from pathlib import Path
root=Path(__file__).resolve().parent
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
summary={'version':'0.14.2','checks':{},'journeys':[],'courses':[],'bosses':[]}
for folder,expected in [('work-checks-01',76),('work-native-01',2),('work-pilot-01',1)]:
    manifest=read(root/folder/'results.json')
    assert len(manifest['jobs'])==expected and all(j['passed'] for j in manifest['jobs']),folder
    summary['checks'][folder]={'assembly':manifest['assemblySha256'],'passed':expected,'reports':[]}
    for p in sorted((root/folder).glob('*/report.json')):
        report=read(p);summary['checks'][folder]['reports'].append({'name':p.parent.name,'passed':report['passed'],'assertions':report.get('assertions',report.get('mechanicAssertions'))})
        if folder!='work-checks-01':continue
        if p.parent.name.startswith('journey-'):
            for r in report['runs']:
                summary['journeys'].append({k:r[k] for k in ['variant','policy','seed','result','wave','health','maxHealth','salvage','itemChoices','augmentChoices','valid','loadout']})
        elif p.parent.name.startswith('course-'):
            for r in report['cases']:
                if r['wave']==3 or r['result']=='Defeat':summary['courses'].append({k:r[k] for k in ['build','seed','rank','result','health','maxHealth','valid','loadout']})
        elif p.parent.name=='bosses':summary['bosses']=[{k:r[k] for k in ['build','seed','rank','result','health','maxHealth','valid','loadout']} for r in report['cases']]
assert all(r['valid'] for r in summary['journeys']+summary['courses']+summary['bosses'])
(root/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
screens=root/'screenshots';screens.mkdir(exist_ok=True)
for name in ['cargo-1280.png','fusion-2560.png','deadeye-1280.png','deadeye-2560.png','deadeye-combat.png']:
    shutil.copy2(root/'work-native-01/approved'/name,screens/name)
files=[]
with zipfile.ZipFile(root/'evidence.zip','w',zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
    for folder in sorted(root.glob('work-*')):
        for p in sorted(folder.rglob('*')):
            if not p.is_file() or 'profile' in p.relative_to(folder).parts or p.suffix not in ['.json','.log','.txt']:continue
            data=p.read_bytes();name=p.relative_to(root).as_posix();archive.writestr(name,data)
            files.append({'file':name,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()})
(root/'evidence-manifest.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
print('Validated',sum(x['passed'] for x in summary['checks'].values()),'jobs;',len(files),'evidence files')
print('Journeys:',[(r['policy'],r['result'],r['wave']) for r in summary['journeys']])
