"""Matched ordinary-loot journeys; production Full PhysX and isolated profiles."""
import concurrent.futures
import hashlib
import json
import subprocess
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PLAYER = ROOT / 'Build/Windows/WalkingHard.exe'
OUT = ROOT / 'QA/v094-journeys'
OUT.mkdir(parents=True, exist_ok=False)
assembly = hashlib.sha256((PLAYER.parent/'WalkingHard_Data/Managed/Assembly-CSharp.dll').read_bytes()).hexdigest()
jobs = [(pool, policy, seed) for pool in ['fresh','partial','unlocked'] for policy in ['storm','gun','siphon'] for seed in [1741,4319]]
started = time.monotonic()

def run(job):
    pool, policy, seed = job
    folder = OUT / f'{pool}-{policy}-{seed}'
    folder.mkdir()
    manifest = dict(pool=pool,policy=policy,seed=seed,mode='Full',assemblySha256=assembly)
    (folder/'manifest.json').write_text(json.dumps(manifest,indent=2))
    command = [str(PLAYER),'-batchmode','-nographics','-progressionReview','-buildDiagnostics','-pool',pool,'-journeyPolicy',policy,'-seeds',str(seed),'-saveDirectory',str(folder/'profile'),'-reviewOutput',str(folder),'-logFile',str(folder/'player.log')]
    result = subprocess.run(command,creationflags=subprocess.CREATE_NO_WINDOW,timeout=1200)
    file = folder/'samples.jsonl'
    sample = json.loads(file.read_text(encoding='utf-8')) if file.exists() else None
    valid = result.returncode==0 and sample is not None and sample['valid']
    print(f'{pool} / {policy} / {seed}: '+(sample['result']+' encounter '+str(sample['wave']) if sample else 'ENGINE FAILURE'),flush=True)
    return dict(manifest=manifest,exitCode=result.returncode,valid=valid,sample=sample)

results=[]
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as workers:
    for future in concurrent.futures.as_completed([workers.submit(run,job) for job in jobs]):
        results.append(future.result())
        (OUT/'results.json').write_text(json.dumps(results,indent=2))
print(f'{len(results)} completed in {time.monotonic()-started:.1f}s; valid={sum(r["valid"] for r in results)}',flush=True)
if not all(r['valid'] for r in results):raise SystemExit(1)
