"""Keep reports and logs, including superseded trials; omit player binaries and profiles."""
import hashlib,json,zipfile
from pathlib import Path
root=Path(__file__).resolve().parent;manifest=[]
with zipfile.ZipFile(root/'evidence.zip','w',zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
    for folder in sorted(root.glob('work-*')):
        if folder.name=='work-assembly':continue
        for p in sorted(folder.rglob('*')):
            if not p.is_file() or 'profile' in p.relative_to(folder).parts or p.suffix not in ['.json','.log','.txt']:continue
            data=p.read_bytes();name=p.relative_to(root).as_posix();archive.writestr(name,data)
            manifest.append({'file':name,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()})
(root/'evidence-manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print(len(manifest),'files;',round((root/'evidence.zip').stat().st_size/1048576,2),'MiB')
