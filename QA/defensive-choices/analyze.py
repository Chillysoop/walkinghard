import argparse, gzip, json, statistics
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('directories',nargs='+');a=p.parse_args();root=Path(__file__).resolve().parent
summary={'batches':[],'groups':[],'pairs':[]}
for directory in a.directories:
    folder=Path(directory);data=json.loads((folder/'results.json').read_text(encoding='utf-8'))
    (root/(folder.name+'.json.gz')).write_bytes(gzip.compress(json.dumps(data).encode('utf-8')))
    summary['batches'].append({'name':folder.name,'assembly':data['assemblySha256'],'jobs':len(data['jobs']),'passed':sum(j['passed'] for j in data['jobs']),'wallSeconds':data.get('wallSeconds')})
    if data['mode']!='matrix':continue
    rows=[r for j in data['jobs'] for r in j.get('samples',[])]
    for pool,policy in sorted(set((r['pool'],r['policy']) for r in rows)):
        for variant in ['v0.11.1','defense-aware']:
            group=[r for r in rows if (r['pool'],r['policy'],r['defenseDraft'])==(pool,policy,variant)]
            summary['groups'].append(dict(pool=pool,policy=policy,variant=variant,n=len(group),clears=sum(len(r['encounters'])==6 for r in group),meanFinalHealth=statistics.mean(r['health'] for r in group),meanHealing=statistics.mean(sum(i['values']['healing'] for i in r['items']) for r in group),endingLoadouts=[r['loadout'] for r in group]))
    for seed,pool,policy in sorted(set((r['seed'],r['pool'],r['policy']) for r in rows)):
        pair=[r for r in rows if (r['seed'],r['pool'],r['policy'])==(seed,pool,policy)];old=next(r for r in pair if r['defenseDraft']=='v0.11.1');new=next(r for r in pair if r['defenseDraft']=='defense-aware')
        summary['pairs'].append(dict(seed=seed,pool=pool,policy=policy,oldCleared=len(old['encounters'])==6,newCleared=len(new['encounters'])==6,oldHealth=old['health'],newHealth=new['health'],oldWave=old['wave'],newWave=new['wave'],oldLoadout=old['loadout'],newLoadout=new['loadout'],oldHealing=sum(i['values']['healing'] for i in old['items']),newHealing=sum(i['values']['healing'] for i in new['items'])))
(root/'summary.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
for group in summary['groups']:print({k:v for k,v in group.items() if k!='endingLoadouts'})
for pair in summary['pairs']:
    if pair['oldCleared']!=pair['newCleared']:print('CHANGED COMPLETION',pair['policy'],pair['pool'],pair['seed'],pair['oldCleared'],pair['newCleared'])
