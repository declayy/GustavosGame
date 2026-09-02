"""Validate actual saved fortress scenes; no rendering or source mutations."""
import argparse
import hashlib
import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Matrix

HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
from fortress import validate, frame_bounds

LANDMARKS={
    1:'Command foundations',2:'Command entrance armored brow',
    3:'Upper command chamber',4:'Gatehouse command booth',
    5:'Gate angled armor cheek',6:'Command flank bastion',
    7:'Shielded energy stack',8:'Strategic command shoulder',
    9:'Crown bridge',10:'Citadel crown wing',
}


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--tiers',type=int,nargs='+',default=list(range(1,11)))
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    report=json.loads((HERE/'native/report.json').read_text())
    recipe_hash=hashlib.sha256((HERE/'fortress.py').read_bytes()).hexdigest()
    evidence=[]
    for tier in args.tiers:
        path=HERE/'native'/f'base_t{tier:02}.blend'
        bpy.ops.wm.open_mainfile(filepath=str(path))
        scene=bpy.context.scene
        resolution=scene.render.resolution_x
        scene.render.resolution_x=scene.render.resolution_y=1024
        check=validate(scene)
        assert check['maxProjectionErrorPixels']<.001,check
        scene.render.resolution_x=scene.render.resolution_y=resolution
        objects=[ob for ob in scene.objects if ob.type=='MESH']
        names={ob.name.split('.')[0] for ob in objects}
        for minimum,name in LANDMARKS.items():
            assert (name in names)==(tier>=minimum),(tier,name,'wrong milestone geometry')
        original={ob.name:ob.matrix_world.copy() for ob in objects}
        entries=[entry for entry in report['assets'] if entry['tier']==tier]
        assert {e['variant'] for e in entries}=={'front_gate','left_flank','rear_service'},(tier,'incomplete views')
        source_hash=hashlib.sha256(path.read_bytes()).hexdigest()
        for entry in entries:
            assert entry['sourceBlendSha256']==source_hash,(entry['id'],'stale source')
            assert entry['recipeSha256']==recipe_hash,(entry['id'],'stale recipe')
            assert entry['meshObjects']==len(objects),(entry['id'],'different mesh inventory')
            assert entry['pixelsPerUnit']==112*resolution/1024,(entry['id'],'changed world scale')
            assert entry['pivot']==[.5,.25],(entry['id'],'changed ground pivot')
            png=HERE/'native'/(entry['id']+'.png')
            assert hashlib.sha256(png.read_bytes()).hexdigest()==entry['pngSha256'],(entry['id'],'changed pixels')
            rot=Matrix.Rotation(math.radians(entry['geometryYaw']),4,'Z')
            for ob in objects:ob.matrix_world=rot@original[ob.name]
            bpy.context.view_layer.update()
            actual_bounds=frame_bounds(scene)
            assert max(abs(a-b) for a,b in zip(actual_bounds,entry['frameBounds']))<.00001,(entry['id'],'wrong view bounds')
        evidence.append({'tier':tier,'sourceSha256':source_hash,'views':len(entries),
                         'milestones':[name for minimum,name in LANDMARKS.items() if tier>=minimum],**check})
        print('NATIVE_FORTRESS_VERIFIED',tier,flush=True)
    (HERE/'native/source-verification.json').write_text(json.dumps({
        'tiers':evidence,'allRequestedTiersVerified':set(args.tiers)==set(range(1,11)),
        'runtimeVerified':False,'qualityApproved':False},indent=2))


if __name__=='__main__':main()
