"""Summarize paired v0.9.5 cases; keep Fast and Full separate."""
import collections
import gzip
import json
import statistics
from pathlib import Path

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
def read(path): return json.loads(path.read_text(encoding='utf-8-sig'))
cases={r['id']:r for r in read(HERE/'fast-cases.json')['cases']}
all_rows=[]; groups=[]; manifests=[]
for mode in ('fast','full'):
    for side in ('baseline','candidate'):
        folder=ROOT/'QA/Simulations'/f'v095-{mode}-{side}'
        manifest=read(folder/'batch.json');manifests.append(dict(configuration=side,**manifest))
        rows=[json.loads(line) for p in sorted(folder.glob('worker-*.jsonl')) for line in p.read_text(encoding='utf-8').splitlines()]
        assert len(rows)==manifest['runs'] and all(r['valid'] for r in rows)
        by=collections.defaultdict(list)
        for r in rows:
            c=cases[r['controlled']['id']];variant=r['controlled']['id'].split('-')[-1]
            by[(c['context'],c['rank'],variant)].append(r)
            all_rows.append(dict(configuration=side,**r))
        for (kit,rank,variant),rs in by.items():
            ds=[d for r in rs for d in r['diagnostics'] if d['id']=='BreachSalvo']
            groups.append(dict(mode=mode,configuration=side,kit=kit,rank=rank,variant=variant,n=len(rs),wins=sum(r['result']=='Complete' for r in rs),waves=statistics.mean(r['waves'] for r in rs),health=statistics.mean(r['health'] for r in rs),salvoBonus=sum(d['staggerBonusTargets'] for d in ds),salvoRecent=sum(d['recentStaggerTargets'] for d in ds),salvoTargets=sum(d['targets'] for d in ds)))
with gzip.open(HERE/'engine-results.jsonl.gz','wt',encoding='utf-8') as stream:
    for row in all_rows:stream.write(json.dumps(row,separators=(',',':'))+'\n')
(HERE/'summary.json').write_text(json.dumps(dict(manifests=manifests,groups=groups),indent=2))
text=['# Matched v0.9.5 engine outcomes','','Identical kits, rarities, order, seeds and worker assignment within each comparison. HP includes zero for defeats. Rows compare existing values to Shroud 8 + the 1.5s Salvo window.','','| Mode | Kit | Rarity | Order / variant | Wins before → after | Waves before → after | HP before → after | Salvo bonus targets before → after |','|---|---|---|---|---|---|---|---|']
for a in groups:
    if a['configuration']!='baseline':continue
    b=next(r for r in groups if r['configuration']=='candidate' and all(r[k]==a[k] for k in ('mode','kit','rank','variant')))
    rank={1:'Common',3:'Rare',5:'Legendary'}[a['rank']]
    text.append(f"| {a['mode']} | {a['kit']} | {rank} | {a['variant']} | {a['wins']}/{a['n']} → {b['wins']}/{b['n']} | {a['waves']:.2f} → {b['waves']:.2f} | {a['health']:.1f} → {b['health']:.1f} | {a['salvoBonus']}/{a['salvoTargets']} → {b['salvoBonus']}/{b['salvoTargets']} |")
(HERE/'engine-summary.md').write_text('\n'.join(text)+'\n',encoding='utf-8')
print(len(all_rows),'valid retained controlled outcomes')
