import collections, gzip, hashlib, json, statistics
from pathlib import Path

root=Path(__file__).resolve().parent
d=json.loads((root/'comparisons/results.json').read_text(encoding='utf-8'));sources=[d]
if (root/'guarded/results.json').exists():sources.append(json.loads((root/'guarded/results.json').read_text(encoding='utf-8')))
jobs=[dict(j,assembly=s['assemblySha256'],batch='initial' if n==0 else 'guarded') for n,s in enumerate(sources) for j in s['jobs']]
drafts=[dict(r,batch=j['batch']) for j in jobs for r in j.get('samples',[])]
summary={'assemblies':[s['assemblySha256'] for s in sources],'fixtureSha256':d['fixtureSha256'],'completedJobs':len(jobs),'drafts':[],'defense':[]}
keys=sorted(set((r['batch'],r['pool'],r['policy'],r['variant']) for r in drafts))
for batch,pool,policy,variant in keys:
    group=[r for r in drafts if (r['batch'],r['pool'],r['policy'],r['variant'])==(batch,pool,policy,variant)]
    ops=[o for r in group for o in r['opportunities'] if o['applied']]
    summary['drafts'].append(dict(batch=batch,pool=pool,policy=policy,variant=variant,count=len(group),rigOfferedRuns=sum(r['rigOffers']>0 for r in group),rigClaimedRuns=sum(r['rigClaims']>0 for r in group),chainEver=sum(r['firstChain']>=0 for r in group),chainEnding=sum(r['chain'] for r in group),changedRuns=sum(r['changes']>0 for r in group),cardsReplaced=len(ops),removedHigherEstimatedGain=sum(o['removedGain']>o['addedGain']+.01 for o in ops),removedPreviouslyBest=sum(o['removed']==o['bestBefore'] for o in ops),added=dict(collections.Counter(o['added'] for o in ops)),removed=dict(collections.Counter(o['removed'] for o in ops))))
for j in jobs:
    if j['kind']=='defense':
        r=j['report'];out={k:v for k,v in r.items() if k!='items'};out['name']=j['name'];out['assembly']=j['assembly'];summary['defense'].append(out)
summary['defense'].sort(key=lambda r:(r['healthMode'],r['weapon'],r['order'],r['ability'],r['name']))
(root/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
for source,target in [('comparisons/results.json','comparisons.json.gz'),('guarded/results.json','guarded.json.gz'),('pilot/results.json','pilot.json.gz'),('regression/results.json','regression.json.gz')]:
    p=root/source
    if p.exists():(root/target).write_bytes(gzip.compress(p.read_bytes()))
print(json.dumps(summary,indent=2))
