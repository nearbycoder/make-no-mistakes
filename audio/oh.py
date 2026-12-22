"""The voices behind the courtroom gasp in real_sfx.py: sixteen local people (Kokoro 82M, Apache 2.0) say oh. Run once, with an environment that has mlx-audio."""
import os; os.environ["HF_HUB_OFFLINE"]="0"
import numpy as np, soundfile as sf
from pathlib import Path
from mlx_audio.tts.utils import load
D=Path.home()/".cache/sam-parable/oh"; D.mkdir(exist_ok=True)
m=load("mlx-community/Kokoro-82M-bf16")
V="af_bella af_nicole af_sarah af_sky am_adam am_michael bf_emma bf_isabella bm_george bm_lewis bf_alice bm_daniel am_onyx bf_lily bm_fable af_kore".split(); W=["Oh!","Ooh!","Oh my!","Ah!"]
for i,v in enumerate(V):
    try:
        a=np.concatenate([np.array(r.audio).reshape(-1) for r in m.generate(text=W[i%4],voice=v,lang_code=v[0],speed=1.0)]); sf.write(D/f"{i:02d}.wav",a,24000); print(v,len(a)/24000)
    except Exception as e: print(v,"FAILED",repr(e)[:150])
