"""Summarize paired encounters without treating repeated seeds as new samples."""
import argparse,json,statistics
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('results');p.add_argument('--output',required=True);a=p.parse_args()
data=json.loads(Path(a.results).read_text(encoding='utf-8-sig'));pairs=[]
for job in data['jobs']:
    rows=job.get('report',{}).get('cases',[])
    assert len(rows)%2==0
    for core,other in zip(rows[::2],rows[1::2]):
        assert core['rig']=='ricochetcore'
        assert all(core[k]==other[k] for k in ['kit','seed','rank','formation','mode','spawned'])
        pairs.append((core,other))
groups=[]
for key in sorted(set((c['mode'],c['kit'],c['rank']) for c,o in pairs)):
    subset=[(c,o) for c,o in pairs if (c['mode'],c['kit'],c['rank'])==key]
    mean=lambda field:round(statistics.mean(c[field]-o[field] for c,o in subset),3)
    groups.append(dict(mode=key[0],kit=key[1],rank=key[2],pairs=len(subset),alternative=subset[0][1]['rig'],healthDelta=mean('health'),killsDelta=mean('kills'),collisionsDelta=mean('collisionHits'),waitDelta=mean('wait'),secondsDelta=mean('seconds'),coreClears=sum(c['result']=='Checkpoint' for c,o in subset),alternativeClears=sum(o['result']=='Checkpoint' for c,o in subset),rebounds=sum(c['rebounds'] for c,o in subset),bonusContacts=sum(c['bonusHits'] for c,o in subset)))
summary={'assemblySha256':data['assemblySha256'],'mode':data['mode'],'encounters':len(pairs)*2,'groups':groups}
Path(a.output).write_text(json.dumps(summary,indent=2),encoding='utf-8')
for g in groups:print(g['mode'],g['kit'],g['rank'],'HP delta',g['healthDelta'],'contact delta',g['collisionsDelta'],'bonus contacts',g['bonusContacts'],'/',g['rebounds'])
