"""Render the saved source without repeating geometry construction."""
import argparse
import json
import sys
from pathlib import Path
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
import bpy
from render import camera_error

parser=argparse.ArgumentParser()
parser.add_argument('--output',type=Path,default=HERE/'output')
parser.add_argument('--only',nargs='*',help='asset types to rerender; omit for all')
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
report=json.loads((args.output/'geometry-report.json').read_text(encoding='utf-8'))
bpy.ops.wm.open_mainfile(filepath=str(args.output/'source'/'tier06.blend'))
scene=bpy.context.scene
assert [scene.render.resolution_x,scene.render.resolution_y]==[1024,1024]
assert scene.render.resolution_percentage==100
assert scene.camera.data.type=='ORTHO'
assert scene.render.image_settings.color_mode=='RGBA'
assets=report['assets']
selected=[a for a in assets if not args.only or a['type'] in args.only]
assert selected, 'no assets selected'
for index,asset in enumerate(selected):
    for other in assets:
        c=bpy.data.collections[other['type']]
        c.hide_render=c.hide_viewport=other['type']!=asset['type']
    bpy.context.view_layer.update()
    report['camera']['maxProjectionErrorPixels']=camera_error(scene,scene.camera)
    scene.render.filepath=str(args.output/asset['file'])
    print('RENDER_START '+str(index+1)+'/'+str(len(assets))+' '+asset['type'],flush=True)
    bpy.ops.render.render(write_still=True)
    print('RENDER_READY '+asset['type'],flush=True)
if not args.only:
    (args.output/'report.json').write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf-8')
else:
    (args.output/'partial-report.json').write_text(json.dumps({**report,'assets':selected},indent=2,ensure_ascii=False),encoding='utf-8')
print('PRODUCTION_PASS '+str(len(selected))+' assets',flush=True)
