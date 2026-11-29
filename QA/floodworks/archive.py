"""Archive diagnostic reports/logs, excluding profiles and executable files."""
from pathlib import Path
import zipfile
root=Path(__file__).resolve().parent
with zipfile.ZipFile(root/'evidence.zip','w',zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
    for folder in sorted(root.glob('work-*')):
        for path in sorted(folder.rglob('*')):
            relative=path.relative_to(root)
            if path.is_file() and 'profile' not in relative.parts and path.suffix in ['.json','.jsonl','.log','.txt']:
                archive.write(path,str(relative))
    for filename in ['assembly-equivalence.json','acceptance.json']:
        path=root/filename
        if path.exists():archive.write(path,filename)
print(root/'evidence.zip')
