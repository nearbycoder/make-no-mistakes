"""The subtitles: script/lines.txt -> game/Assets/Resources/lines.json"""
import json
from common import ROOT, lines
L = [{k: l[k] for k in ("id", "who", "text")} for l in lines()]
(ROOT / "game/Assets/Resources/lines.json").write_text(json.dumps({"lines": L}, ensure_ascii=False, indent=0))
print(len(L), "lines")
