"""Summarize native comparisons without treating repeated seeds as independent games."""
import json, statistics
from pathlib import Path
root=Path(__file__).resolve().parent
def read(name):return json.loads((root/name/'results.json').read_text(encoding='utf-8'))
def cases(batch):return [row for job in batch['jobs'] for row in job['report']['cases']]
core=read('work-core-01');matrix=read('work-matrix-01')
core_rows=cases(core);matrix_rows=cases(matrix)
core_pairs=[]
for before in (r for r in core_rows if r['bonus']==8):
    after=next(r for r in core_rows if r['bonus']==10 and all(r[k]==before[k] for k in ['seed','rank','context']))
    core_pairs.append({**{k:before[k] for k in ['seed','rank','context']},'before':before,'after':after,'healthDelta':after['health']-before['health'],'secondsDelta':after['seconds']-before['seconds'],'rigDamageDelta':after['damage']-before['damage']})
contract_pairs=[]
for row in (r for r in matrix_rows if r['contract']!='standard'):
    before=next(r for r in matrix_rows if r['contract']=='standard' and all(r[k]==row[k] for k in ['seed','rank','build','formation']))
    contract_pairs.append({**{k:row[k] for k in ['seed','rank','build','formation','contract']},'healthDelta':row['health']-before['health'],'spawnDelta':row['spawned']-before['spawned'],'heavyDelta':row['heavies']-before['heavies'],'waitDelta':row['wait']-before['wait']})
means=[]
for rank in [1,3]:
    for contract in ['standard','rush','freight','cargo']:
        rows=[r for r in matrix_rows if r['rank']==rank and r['contract']==contract]
        means.append({'rank':rank,'contract':contract,'encounters':len(rows),**{k:statistics.mean(r[k] for r in rows) for k in ['health','spawned','heavies','carriers','detonations','wait','peak']}})
summary={'assemblySha256':core['assemblySha256'],'corePairs':core_pairs,'contractPairs':contract_pairs,'contractMeans':means,'limits':'Full PhysX fixed kits; two seeds. Timed checkpoints can carry survivors. This is not a human win-rate estimate. Parallel outcomes need serial confirmation for marginal claims.'}
assert core['assemblySha256']==matrix['assemblySha256']
(root/'comparison-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
print('Core pairs:',len(core_pairs),'contract pairs:',len(contract_pairs))
for m in means:print(m['rank'],m['contract'],'HP',round(m['health'],1),'arrivals',round(m['spawned'],1),'heavies',round(m['heavies'],1),'carriers',round(m['carriers'],1))
