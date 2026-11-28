"""Retain and summarize v0.9.4 evidence without pooling test modes."""
import collections
import gzip
import json
import statistics
from pathlib import Path

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
def read(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def lines(path):return [json.loads(line) for line in path.read_text(encoding='utf-8').splitlines()]
def avg(rows,key):return round(statistics.mean(r[key] for r in rows),3)
def retain(name,rows):
    with gzip.open(HERE/name,'wt',encoding='utf-8') as stream:
        for row in rows:stream.write(json.dumps(row,separators=(',',':'))+'\n')

traces=lines(ROOT/'QA/v094-loot-audit/loot-traces.jsonl')
assert len(traces)==432, 'Wait for all 432 draft traces.'
new_ids={item for trace in traces for item in trace['seen']}
assert len(new_ids)==30
retain('loot-traces.jsonl.gz',traces)
loot=[]
for pool in ['fresh','partial','unlocked']:
    for policy in ['all','pinball','storm','sever','gun','close','siphon']:
        rs=[r for r in traces if r['pool']==pool and (policy=='all' or r['policy']==policy)]
        if not rs:continue
        loot.append(dict(pool=pool,policy=policy,n=len(rs),**{k:avg(rs,k) for k in ['picks','copyOffers','fusionOffers','fusions','linkedPicks','newOffers','newClaims','uniqueNewOffers','uniqueNewClaims','links','firstLinkPick']}))

combat=[];groups=[];manifests=[]
for mode in ['fast','full']:
    folder=ROOT/'QA/Simulations'/('v094-diagnostics-'+mode)
    meta=read(folder/'batch.json');manifests.append(meta)
    rs=[r for path in sorted(folder.glob('worker-*.jsonl')) for r in lines(path)]
    assert len(rs)==meta['runs'] and all(r['valid'] for r in rs)
    combat+=rs
    by=collections.defaultdict(list)
    for r in rs:by[(r['controlled']['context'],r['controlled']['rank'],r['controlled']['id'].split('-')[-1])].append(r)
    for (context,rank,variant),samples in by.items():
        ds=[d for r in samples for d in r['diagnostics']]
        salvo=[d for d in ds if d['id']=='BreachSalvo']
        shroud=[d for d in ds if d['id']=='staticshroud'];grounding=[d for d in ds if d['id']=='grounding']
        row=dict(mode=mode,context=context,rank=rank,variant=variant,n=len(samples),wins=sum(r['result']=='Complete' for r in samples),health=avg(samples,'health'),waves=avg(samples,'waves'),elapsed=avg(samples,'elapsed'),marks=sum(d['marks'] for d in ds),discharges=sum(d['discharges'] for d in ds),overwritten=sum(d['overwritten'] for d in ds),salvoTargets=sum(d['targets'] for d in salvo),salvoPriorStagger=sum(d['priorStagger'] for d in salvo))
        for label,items in [('shroud',shroud),('grounding',grounding)]:
            row[label+'Granted']=round(sum(d['barrierCreated'] for d in items)/len(samples),2)
            row[label+'Absorbed']=round(sum(d['barrierAbsorbed'] for d in items)/len(samples),2)
            row[label+'AbsorbedPerSecond']=round(sum(d['barrierAbsorbed'] for d in items)/sum(r['elapsed'] for r in samples),3)
        row['rangeWait']=round(sum(sum(i['values']['rangeWait'] for i in r['items']) for r in samples)/len(samples),2)
        row['reload']=round(sum(sum(i['values']['reload'] for i in r['items']) for r in samples)/len(samples),2)
        groups.append(row)
retain('controlled-results.jsonl.gz',combat)

journeys=read(ROOT/'QA/v094-journeys/results.json')
assert len(journeys)==18, 'Wait for all 18 ordinary-loot journeys.'
for journey in journeys:
    m=journey['manifest']
    source=ROOT/'QA/v094-journeys'/f"{m['pool']}-{m['policy']}-{m['seed']}"/'samples.jsonl'
    if source.exists():journey['sample']=read(source)
legacy=ROOT/'QA/v094-legacy/projected-1741-storm-discovery-adaptive'
legacy_sample=read(legacy/'samples.jsonl')
journeys.append(dict(manifest=read(legacy/'manifest.json'),valid=legacy_sample['valid'],sample=legacy_sample))
retain('journeys.jsonl.gz',journeys)
journeyGroups=[]
for pool in ['fresh','partial','unlocked','legacy']:
    for policy in ['all','storm','gun','siphon']:
        rs=[r['sample'] for r in journeys if r['manifest']['pool']==pool and (policy=='all' or r['manifest']['policy']==policy) and r['valid']]
        if not rs:continue
        new_equipped=statistics.mean(len({i['item'] for i in r['items'] if i['equipped'] and i['item'] in new_ids}) for r in rs)
        journeyGroups.append(dict(pool=pool,policy=policy,n=len(rs),wins=sum(r['result']=='Complete' for r in rs),encounter=avg(rs,'wave'),fusions=avg(rs,'fusions'),newFinalIdentities=round(new_equipped,2)))
summary=dict(manifests=manifests,loot=loot,combat=groups,journeys=journeyGroups,journeyValid=sum(r['valid'] for r in journeys),journeyCases=len(journeys))
(HERE/'summary.json').write_text(json.dumps(summary,indent=2))
text=['# Engine comparison summary','','## Draft-only pool audits','','| Pool | Traces | Exact-copy cards | Fusion-ready cards | Actual fusions | Linked picks | New identities offered / claimed |','|---|---:|---:|---:|---:|---:|---:|']
for r in loot:
    if r['policy']=='all':text.append(f"| {r['pool']} | {r['n']} | {r['copyOffers']:.2f} | {r['fusionOffers']:.2f} | {r['fusions']:.2f} | {r['linkedPicks']:.2f} | {r['uniqueNewOffers']:.2f} / {r['uniqueNewClaims']:.2f} |")
text+=['','## Controlled eight-wave combat','','| Mode | Kit | Rarity | Variant | Wins | Cleared waves | HP | Salvo stagger targets / all |','|---|---|---|---|---:|---:|---:|---:|']
for r in sorted(groups,key=lambda r:(r['mode'],r['context'],r['rank'],r['variant'])):
    text.append(f"| {r['mode']} | {r['context']} | { {1:'Common',3:'Rare'}[r['rank']]} | {r['variant']} | {r['wins']}/{r['n']} | {r['waves']:.2f} | {r['health']:.1f} | {r['salvoPriorStagger']} / {r['salvoTargets']} |")
text+=['','## Rare action delays','','Mean seconds per run. Exposure differs when one build survives longer.','','| Mode | Kit | Variant | Reach wait | Reload | Combat elapsed |','|---|---|---|---:|---:|---:|']
for r in sorted(groups,key=lambda r:(r['mode'],r['context'],r['variant'])):
    if r['rank']==3:text.append(f"| {r['mode']} | {r['context']} | {r['variant']} | {r['rangeWait']:.1f} | {r['reload']:.1f} | {r['elapsed']:.1f} |")
text+=['','## Ordinary full-physics journeys','','Policy is a drafting preference, not proof of the assembled archetype. New equipped identities are counted at the end; surviving longer permits more drafts.','','| Pool | Policy | Wins | Encounter reached | Fusions | New identities equipped |','|---|---|---:|---:|---:|---:|']
for r in journeyGroups:text.append(f"| {r['pool']} | {r['policy']} | {r['wins']}/{r['n']} | {r['encounter']:.2f} | {r['fusions']:.2f} | {r['newFinalIdentities']:.2f} |")
(HERE/'engine-summary.md').write_text('\n'.join(text)+'\n',encoding='utf-8')
print(len(traces),'draft traces;',len(combat),'controlled outcomes;',len(journeys),'journeys')
