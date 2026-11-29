"""Package reproducible data and selected native captures; exclude binaries and live profiles."""
import hashlib, json, shutil, zipfile
from pathlib import Path

root=Path(__file__).resolve().parent
captures=['choice-1280.png','choice-2560.png','cargo-fusion-preview-1280.png',
          'cargo-fused-1280.png','tap-1280.png','tap-failed-1280.png',
          'ordinary-branch-checkpoint.png','ordinary-branch-combat.png',
          'dredger-pickup.png','dredger-windup.png','formation-FloodConvoy.png',
          'formation-FloodCarriers.png','journey-sluicekeeper.png']
screens=root/'screenshots';screens.mkdir(exist_ok=True)
for name in captures: shutil.copy2(root/'work-native-03/district'/name,screens/name)
files=[]
for folder in sorted(root.glob('work-*')):
    if folder.name=='work-assembly': continue
    for path in sorted(folder.rglob('*')):
        if not path.is_file() or 'profile' in path.relative_to(folder).parts: continue
        if path.suffix in ('.json','.log','.txt') or folder.name=='work-harness-notes':
            files.append(path)
manifest=[]
with zipfile.ZipFile(root/'evidence.zip','w',zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
    for path in files:
        data=path.read_bytes();name=path.relative_to(root).as_posix()
        archive.writestr(name,data)
        manifest.append({'file':name,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()})
(root/'evidence-manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print(len(files),'evidence files;',len(captures),'selected screenshots;',
      round((root/'evidence.zip').stat().st_size/1048576,2),'MiB ZIP')
