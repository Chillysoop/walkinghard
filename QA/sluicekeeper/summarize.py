"""Summarize the immutable-player, Full PhysX paired orders and boss matrix."""
import argparse, json, statistics
from pathlib import Path

root = Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--suffix',default='-release');args=p.parse_args()
def read(mode):
    manifest = json.loads((root / ('work-' + mode + args.suffix) / 'results.json').read_text(encoding='utf-8'))
    assert all(j['passed'] for j in manifest['jobs'])
    return manifest, [c for j in manifest['jobs'] for c in j['report']['cases']]

orders, courses = read('orders')
boss, fights = read('boss')
assert orders['assemblySha256'] == boss['assemblySha256']
def mean(rows, key): return round(statistics.mean(r[key] for r in rows), 3)
def group(rows):
    return dict(n=len(rows), clears=sum(r['result']=='Complete' for r in rows),
        defeats=sum(r['result']=='Defeat' for r in rows), timeouts=sum(r['result']=='Timeout' for r in rows),
        meanEndingHealthPercent=round(statistics.mean(r['health']/r['maxHealth']*100 for r in rows), 2),
        meanSeconds=mean(rows,'seconds'), meanReachWait=mean(rows,'reachWait'),
        meanSurges=mean(rows,'surges'), meanInterrupts=mean(rows,'breaks'),
        meanHealing=mean(rows,'healing'), meanGuardedDamage=mean(rows,'guardedDamage'),
        meanExposedDamage=mean(rows,'exposedDamage'))

summary = dict(assemblySha256=orders['assemblySha256'],
    scope='Authored fixed kits, Full PhysX. Courses carry health/survivors through three fights. Boss starts with normal health/full ultimate countdown. No human or natural-loot win-rate inference.',
    orders={}, boss={}, pairs=[])
for rank in [1,3]:
    label = 'Common' if rank==1 else 'Rare'
    summary['orders'][label] = {v:group([r for r in courses if r['rank']==rank and r['variant']==v]) for v in ['current-order','stagger-first']}
    summary['boss'][label] = {b:group([r for r in fights if r['rank']==rank and r['build']==b]) for b in dict.fromkeys(r['build'] for r in fights)}
    for seed in sorted(set(r['seed'] for r in courses)):
        a,b = [next(r for r in courses if r['rank']==rank and r['seed']==seed and r['variant']==v) for v in ['current-order','stagger-first']]
        summary['pairs'].append(dict(rank=rank,seed=seed,current=a['result'],alternate=b['result'],
            healthPercentagePointDelta=round((b['health']/b['maxHealth']-a['health']/a['maxHealth'])*100,2),
            currentWave=a['wave'],alternateWave=b['wave'],reachWaitDelta=round(b['reachWait']-a['reachWait'],2)))
(root/'balance-summary.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
print(json.dumps(summary,indent=2))
