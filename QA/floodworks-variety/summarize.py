import json, statistics, collections
from pathlib import Path
root=Path(__file__).resolve().parent
summary={}
def mean(a):return round(statistics.mean(a),3) if a else None
for mode in ['balance','natural']:
    rows=[];sources=[]
    for path in (root/('work-'+mode)).glob('*/report.json'):
        d=json.loads(path.read_text(encoding='utf-8-sig'));rows+=d.get('cases',[]);sources+=d.get('sources',[])
    groups=collections.defaultdict(list)
    for r in rows:groups[(r['encounter'],r['variant'],r['build'],r['rank'] if mode=='balance' else 'drafted')].append(r)
    summary[mode]={'count':len(rows),'sources':sources,'groups':[],'pairs':[]}
    for key,rs in sorted(groups.items()):
        summary[mode]['groups'].append(dict(zip(['encounter','variant','build','rank'],key))|{'n':len(rs),'clears':sum(r['result']=='Complete' for r in rs),'healthPct':mean([100*r['health']/r['maxHealth'] for r in rs]),'damage':mean([r['damage'] for r in rs]),'seconds':mean([r['seconds'] for r in rs]),'surges':mean([r['surges'] for r in rs]),'breaks':mean([r['breaks'] for r in rs]),'reachWait':mean([r['reachWait'] for r in rs]),'survivors':mean([r['carried'] for r in rs])})
    pairgroups=collections.defaultdict(dict)
    for r in rows:pairgroups[(r['seed'],r['build'],r['rank'],r['encounter'])]['candidate' if 'candidate' in r['variant'] else 'default']=r
    for key,variants in sorted(pairgroups.items()):
        if len(variants)!=2:continue
        a,b=variants['default'],variants['candidate']
        summary[mode]['pairs'].append({'seed':key[0],'build':key[1],'rank':key[2] if mode=='balance' else 'drafted','encounter':key[3],'default':a['result'],'candidate':b['result'],'healthPctDelta':100*(b['health']/b['maxHealth']-a['health']/a['maxHealth']),'secondsDelta':b['seconds']-a['seconds'],'surgesDelta':b['surges']-a['surges']})
checks=root/'work-checks/economy/report.json'
if checks.exists():summary['economy']=json.loads(checks.read_text(encoding='utf-8-sig')).get('economy',[])
(root/'balance-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
for mode in ['balance','natural']:
 print(mode,summary[mode]['count'],'encounters')
 for e in ['course','boss','drainage']:
  for variant in ['default','candidate']:
   rs=[r for r in summary[mode]['groups'] if r['encounter']==e and r['variant'].endswith(variant)]
   if rs:print(e,variant,sum(r['clears'] for r in rs),'/',sum(r['n'] for r in rs),'mean hp%',mean([r['healthPct'] for r in rs]))
