"""Summarize only completed, corrected comparison cohorts."""
import json, statistics as st
from pathlib import Path
root=Path(__file__).resolve().parent
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def reports(folder):
    manifest=read(root/folder/'results.json');assert all(j['passed'] for j in manifest['jobs']),folder
    return [read(p) for p in sorted((root/folder).glob('*/report.json'))]
deadeye=[c for r in reports('work-deadeye-01') for c in r['cases']]
cargo=reports('work-cargo-02');tap=[c for r in reports('work-tap-02') for c in r['cases']]
assert len(deadeye)==80 and all(r['valid'] for r in deadeye)
assert len(tap)==36 and all(r['valid'] and (r['result']=='Defeated' or r['wave']==14) for r in tap)
assert len(cargo)==6 and sum(len(r['samples']) for r in cargo)==12000 and sum(len(r['cases']) for r in cargo)==12
def brief(row):
    return {k:v for k,v in row.items() if k not in ['items','sources','fights']}
summary={'deadeye':[],'cargo':[],'tap':[],'cargoContinuations':[],'tapContinuations':[brief(r) for r in tap],
         'reroll':read(root/'reroll-summary.json'),'lineage':read(root/'assembly-lineage.json')}
summary['serialConfirmation']=[brief(c) for r in reports('work-confirm-01') for c in r['cases']]
assert len(summary['serialConfirmation'])==20
assert summary['lineage']['onlyReviewedChanges']
for rank in [1,3]:
    for encounter in ['FloodConvoy','EliteShift']:
        for variant in ['baseline','gravity','push','counterguard','duelist']:
            rows=[r for r in deadeye if (r['rank'],r['encounter'],r['variant'])==(rank,encounter,variant)]
            assert len(rows)==4
            summary['deadeye'].append({'rank':rank,'encounter':encounter,'variant':variant,'n':4,
                'clears':sum(r['result']=='Drafting' for r in rows),
                'healthPercent':st.mean(100*r['health']/r['maxHealth'] for r in rows),
                **{k:st.mean(r[k] for r in rows) for k in ['damage','healing','wait','reachWait','shieldSeconds','closedShieldSeconds','seconds']}})
for report in cargo:
    samples=report['samples'];base=[r for r in samples if r['variant']=='baseline'];candidate=[r for r in samples if r['variant']=='affordable']
    for b,c in zip(base,candidate):
        assert all(b[k]==c[k] for k in ['seed','wallet','gear','gearPrice'])
        if b['affordableCopy']:assert b['copy']==c['copy'] and b['copyPrice']==c['copyPrice']
    assert all(not r['missedAffordable'] for r in samples)
    summary['cargoContinuations']+=[brief(r) for r in report['cases']]
for variant in ['baseline','affordable']:
    rows=[s for r in cargo for s in r['samples'] if s['variant']==variant]
    summary['cargo'].append({'variant':variant,'samples':len(rows),
        **{k:sum(r[k] for r in rows) for k in ['affordableCopy','affordableGear','purchased','missedAffordable','fusions']},
        'salvageSpent':sum(r['selectedPrice'] for r in rows if r['purchased'])})
for hp in [25,50]:
    for risk in [0,8,16]:
        rows=[r for r in tap if r['variant']==f'hp{hp}-risk{risk}'];assert len(rows)==6
        summary['tap'].append({'startHealthPercent':hp,'riskPercent':risk,'n':6,'clears':sum(r['result']=='Drafting' for r in rows),
            'meanEndHealthPercent':st.mean(100*r['health']/r['maxHealth'] for r in rows),
            'meanMinimumIntegrity':st.mean(r['minHealth'] for r in rows),
            'defeats':[{'policy':r['policy'],'seed':r['seed'],'wave':r['wave']} for r in rows if r['result']=='Defeated']})
summary['validation']={}
for folder in ['work-regression-01','work-checks-01','work-pilot-final']:
    m=read(root/folder/'results.json');assert all(j['passed'] for j in m['jobs']),folder
    summary['validation'][folder]={'passed':len(m['jobs']),'assembly':m['assemblySha256']}
summary['excluded']='work-cargo-01 uses the buyer that can overlook an affordable offer. work-tap-01 has an unaligned skip-control RNG. Initial reports and intentional stops remain evidence, not final balance conclusions.'
(root/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
for k in ['cargo','tap','validation']:print(k,summary[k])
