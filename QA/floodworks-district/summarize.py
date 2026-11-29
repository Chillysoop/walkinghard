"""Produce a compact, auditable summary without treating interrupted risk tails as passes."""
import collections, hashlib, json, math, statistics
from pathlib import Path

root=Path(__file__).resolve().parent
def read(path): return json.loads(path.read_text(encoding='utf-8-sig'))
ordinary=[]; fixed=[]; risk=[]; budgets=[]
for p in (root/'work-journeys-01').glob('*/report.json'):
    ordinary += [r for r in read(p)['runs'] if r['variant']=='ordinary-loot']
for p in (root/'work-balance-01').glob('river-*/report.json'): fixed+=read(p)['runs']
for p in (root/'work-risk-01').glob('*/report.json'):
    report=read(p);assert report['passed'],p
    risk+=report['runs'];budgets+=report['budgets']
assert len(ordinary)==16 and all(r['valid'] and r['result']=='Complete' and r['wave']==21 and r['itemChoices']==20 and r['augmentChoices']==5 for r in ordinary)
assert len(fixed)==48 and all(r['valid'] for r in fixed)
assert len(risk)==12 and len(budgets)==12 and all(r['valid'] for r in risk)
for key in {(r['seed'],r['policy']) for r in budgets}:
    pair=sorted([r for r in budgets if (r['seed'],r['policy'])==key],key=lambda r:r['risk'])
    assert len(pair)==2
    for field in ['health','maxHealth','salvage','offer','rank','copyCost','discoveryCost']:
        assert pair[0][field]==pair[1][field],(key,field)
    for row in pair: assert row['harm']==math.ceil(row['maxHealth']*round(row['risk'],2))

def brief(r):
    keys=['variant','policy','pool','seed','district','result','wave','health','maxHealth','salvage','itemChoices','augmentChoices','valid','loadout']
    return {**{k:r[k] for k in keys},'healthPercent':100*r['health']/r['maxHealth'],
            'middleFights':[{k:w[k] for k in ['wave','health','kills','hitsTaken','rangedDamage','carried']} for w in r['fights'] if 8<=w['wave']<=14]}
summary={'ordinaryJourneys':[brief(r) for r in ordinary],
         'riskContinuations':[brief(r) for r in risk], 'riskBudgets':budgets,
         'fixedEncounters':[], 'economicTotals':[], 'validation':{}}
summary['cargoAffordability']=[]
for p in sorted((root/'work-middle-checkpoints').glob('*.json')):
    graph=read(p)['graph'];nodes=graph['objects'];roots={r['name']:r['value'] for r in graph['roots']}
    def fields(index): return {f['name']:f['value'] for f in nodes[index]['fields']}
    deck=fields(roots['Deck']);owned={}
    # These six frozen, fully unlocked decks contain no excluded definitions
    # other than fists, basic mount placeholders and augment modules.
    for index in nodes[deck['Items']]['values']:
        f=fields(index);item=nodes[f['def']]['text'];rank=int(nodes[f['rank']]['text'])
        if index==deck['<Fists>k__BackingField'] or rank>=5 or item.startswith(('basic','aug')): continue
        owned[item]=max(rank,owned.get(item,0))
    policy,seed,_=p.stem.split('-')
    budget=next(b for b in budgets if b['policy']==policy and b['seed']==int(seed))
    affordable={item:rank for item,rank in owned.items() if [0,12,18,26,36][rank]<=budget['salvage']}
    summary['cargoAffordability'].append({'snapshot':p.name,'salvage':budget['salvage'],
        'offeredCopyCost':budget['copyCost'],'offeredGearCost':budget['discoveryCost'],
        'affordableOwnedAlternatives':affordable})
for key in sorted({(r['variant'],r['policy']) for r in fixed}):
    rows=[r for r in fixed if (r['variant'],r['policy'])==key]
    summary['fixedEncounters'].append({'encounter':key[0],'build':key[1],'samples':len(rows),
        'cleared':sum(r['result']=='Drafting' for r in rows),'meanEndHealthPercent':statistics.mean(r['health']/r['maxHealth']*100 for r in rows),
        'meanSeconds':statistics.mean(r['seconds'] for r in rows)})
for risk_percent in [8,16]:
    rows=[r for r in budgets if round(r['risk']*100)==risk_percent]
    summary['economicTotals'].append({'riskPercent':risk_percent,'samples':sum(r['samples'] for r in rows),
        'successes':sum(r['successes'] for r in rows),'blocked':sum(r['blocked'] for r in rows),
        'meanIntegrityLost':sum(r['healthLost'] for r in rows)/sum(r['samples'] for r in rows),
        'meanMaxIntegrityPercentLost':statistics.mean(r['healthLost']/r['samples']/r['maxHealth']*100 for r in rows)})
for name in ['work-checks-02','work-native-03','work-native-regression-01','work-balance-01']:
    d=read(root/name/'results.json');assert all(j['passed'] for j in d['jobs']),name
    summary['validation'][name]={'assembly':d['assemblySha256'],'jobs':[{k:j.get(k) for k in ['name','passed','assertions']} for j in d['jobs']]}
d=read(root/'work-regression-01/results.json')
summary['validation']['coreVariety']={'passed':sum(j['passed'] for j in d['jobs']),'total':len(d['jobs']),
    'failed':[j['name'] for j in d['jobs'] if not j['passed']]}
assert summary['validation']['coreVariety']['failed']==['core-reroll-1741']
summary['validation']['formationComparisons']=sum(len(b['report']['cases']) for b in read(root/'work-formations-01/results.json')['batches'])
summary['validation']['legacyResume']=read(root/'work-legacy-resume/report.json')['passed']
native=read(root/'work-native-03/district/report.json');summary['nativeFrames']=native['performance']
summary['assemblyLineage']=read(root/'assembly-lineage.json');assert summary['assemblyLineage']['onlyReviewedChanges']
summary['excludedEvidence']='Initial risk tails used a later loadout maximum for their second cost. Eight jobs were intentionally stopped after retaining their valid ordinary-loot run. All risk recommendations use the corrected work-risk-01 cohort only.'
(root/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
print('Ordinary journeys:',len(ordinary),'fixed encounters:',len(fixed),'risk continuations:',len(risk))
print('Economics:',summary['economicTotals'])
for r in risk: print(r['policy'],r['seed'],r['variant'],r['result'],r['wave'],round(r['health']/r['maxHealth']*100,2),'salvage',r['salvage'])
