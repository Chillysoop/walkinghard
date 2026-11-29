"""Summarize measured outcomes; no tuning edits or removed losing samples."""
import collections, gzip, json, statistics
from pathlib import Path
root=Path(__file__).resolve().parent
source=json.loads((root/'comparisons/results.json').read_text(encoding='utf-8'))
rows=[r for j in source['jobs'] for r in j.get('report',{}).get('cases',[])]
summary={'comparisonAssembly':source['assemblySha256'],'bossCases':len(rows),'bossGroups':[],'journeys':[],'reroll':[]}
for rank in [1,3,5]:
    for build in ['paired-katana','separated-katana','greatsword','paired-edge']:
        group=[r for r in rows if r['rank']==rank and r['build']==build]
        if not group:continue
        def total(r,k):return sum(i['values'].get(k,0) for i in r['items'])
        result={'rank':rank,'build':build,'outcomes':dict(collections.Counter(r['result'] for r in group))}
        for key in ['seconds','health','damageTaken','healing']:result[key]=statistics.mean(r[key] for r in group)
        for key in ['direct','collision','rangeWait','outOfReachWait','obstructedWait']:result[key]=statistics.mean(total(r,key) for r in group)
        result['arrivalWait']=result['rangeWait']-result['outOfReachWait']-result['obstructedWait']
        result['rigDamage']=statistics.mean(sum(i['values']['direct'] for i in r['items'] if i['item']=='bladedancer') for r in group)
        summary['bossGroups'].append(result)
for j in source['jobs']:
    if j['kind']=='journey':
        s=j['samples'][0];out={k:s[k] for k in ['pool','seed','result','wave','health','loadout','bladeDraft','valid']}
        out['equipped']=[(i['item'],i['rarity']) for i in s['items'] if i['equipped']]
        out['samuraiOffers']=sum(x in ['windkatana','CrescentDraw','PetalFlurry','bladedancer','thousandcuts'] for d in s['drafts'] for x in d['offerIds'])
        out['rigOffers']=sum(x=='bladedancer' for d in s['drafts'] for x in d['offerIds'])
        out['readyChainDrafts']=sum(d.get('bladeChainPossible',False) for d in s['drafts'])
        out['samuraiDamage']=[(i['item'],i['values']['direct']+i['values']['collision']) for i in s['items'] if i['item'] in ['windkatana','CrescentDraw','PetalFlurry','bladedancer','thousandcuts']]
        summary['journeys'].append(out)
    if j['kind']=='core':
        s=j['report'];out={k:s[k] for k in ['result','health','loadout','waves','passed','draftChecks','modelChecks','orderErrors','visibleSpawns']};out['name']=j['name'];out['waveReports']=s['reports']
        lines=(root/'comparisons'/j['name']/'player.log').read_text(encoding='utf-8-sig').splitlines()
        out['choices']=[json.loads(line.split('REROLL_DRAFT ',1)[1]) for line in lines if line.startswith('REROLL_DRAFT ')];summary['reroll'].append(out)
audit=root/'draft-audit/results.json'
if audit.exists():
    a=json.loads(audit.read_text(encoding='utf-8'));summary['auditAssembly']=a['assemblySha256'];summary['draftAudit']=[]
    for job in a['jobs']:
        samples=job.get('samples',[])
        if not samples:continue
        summary['draftAudit'].append({'mode':job['name'],'count':len(samples),'rigOfferedRuns':sum(r['bladeRigOffers']>0 for r in samples),'rigClaimedRuns':sum(r['bladeRigClaims']>0 for r in samples),'chainEver':sum(r['firstBladeChainPick']>=0 for r in samples),'chainEnding':sum(r['bladeChain'] for r in samples),'samuraiEquippedEnding':sum(any(x in ['windkatana','CrescentDraw','PetalFlurry','bladedancer','thousandcuts'] for x in r['equipped']) for r in samples)})
(root/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
for relative,name in [('comparisons/results.json','comparisons.json.gz'),('draft-audit/results.json','draft-audit.json.gz'),('final-regression/results.json','final-regression.json.gz'),('checks-02/results.json','initial-checks-passing.json.gz')]:
    path=root/relative
    if path.exists():
        with gzip.open(root/name,'wb') as f:f.write(path.read_bytes())
print(json.dumps(summary,indent=2))
