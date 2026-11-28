import argparse,collections,gzip,json,statistics
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('--input',default='QA/v010-validation/results.json');a=p.parse_args()
root=Path(__file__).resolve().parent
raw=json.loads(Path(a.input).read_text(encoding='utf-8'))
assert all(j['passed'] for j in raw['jobs'])
with gzip.open(root/'validation-results.json.gz','wt',encoding='utf-8') as f:json.dump(raw,f,separators=(',',':'))
groups=collections.defaultdict(list);journeys=[];validation=[];comparisons=[]
for job in raw['jobs']:
    name=job['name'];r=job.get('report',{})
    validation.append({'name':name,'passed':job['passed'],'exitCode':job.get('exitCode'),'assertions':r.get('assertions',r.get('mechanicAssertions')),'wallSeconds':job.get('wallSeconds')})
    if name.startswith(('baseline-','candidate-')):
        assert len(r['cases'])==18 and all(c['valid'] for c in r['cases'])
        comparisons+=r['cases']
        for c in r['cases']:groups[c['formation'],c['variant']].append(c)
    if job['kind']=='journey':
        for c in job['samples']:
            journeys.append({k:c.get(k) for k in ['pool','seed','result','wave','health','valid','loadout','errors']})
summary=[];lines=['# Matched encounter outcomes','','Full PhysX, two seeds and six fixed builds per side. Starting kits use Rare weapons and Uncommon supports; checkpoint success may carry surviving enemies. These are not human journey win rates.','','| Encounter | Rules | Checkpoints | Mean health | Mean survivors | Mean arrivals | Mean gunners | Peak near crowd |','| --- | --- | --- | --- | --- | --- | --- | --- |']
for (formation,variant),cases in sorted(groups.items()):
    row={'formation':formation,'variant':variant,'cases':len(cases),'checkpoints':sum(c['result']=='Checkpoint' for c in cases),'health':statistics.mean(c['health'] for c in cases),'survivors':statistics.mean(c['carried'] for c in cases),'arrivals':statistics.mean(c['spawned'] for c in cases),'gunners':statistics.mean(c['shooters'] for c in cases),'peakCrowd':max(c['peakCrowd'] for c in cases),'crossingSteps':sum(c.get('crossingSteps',0) for c in cases)}
    summary.append(row);lines.append(f"| {formation} | {variant} | {row['checkpoints']}/{len(cases)} | {row['health']:.1f} | {row['survivors']:.1f} | {row['arrivals']:.1f} | {row['gunners']:.1f} | {row['peakCrowd']} |")
assert len(comparisons)==72
output={'assemblySha256':raw['assemblySha256'],'comparisons':summary,'journeys':journeys,'validation':validation}
(root/'summary.json').write_text(json.dumps(output,indent=2)+'\n',encoding='utf-8')
(root/'engine-summary.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
(root/'comparison-cases.json').write_text(json.dumps(comparisons,indent=2)+'\n',encoding='utf-8')
print('Archived',len(comparisons),'matched encounters and',len(journeys),'journeys.')
