import sys, json, math
from pathlib import Path
sys.path.insert(0, str(Path(__file__).parent))
import bpy
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
from rig import make_camera

cfg=json.loads((Path(__file__).parent/'projection.json').read_text())
cam=make_camera(bpy.context.scene, cfg)
assert cam is not None, 'Render camera missing'
bpy.context.view_layer.update()
errors=[]
for x,y,z in [(0,0,0),(1,0,0),(0,1,0),(0,0,1),(-2,0,-2),(2,0,2),(1,3,-1)]:
    q=world_to_camera_view(bpy.context.scene,cam,Vector((x,z,y)))
    actual=(q.x*1024,(1-q.y)*1024)
    expected=(512+112*(x+z)/math.sqrt(2),768+112*((x-z)/(2*math.sqrt(2))-y*math.sqrt(3)/2))
    error=max(abs(a-b) for a,b in zip(actual,expected)); errors.append(error)
    assert error<0.001, (x,y,z,actual,expected,error)
assert cam.data.type=='ORTHO'
print('RIG_TEST_PASS '+json.dumps({'landmarks':7,'maxErrorPixels':max(errors)}),flush=True)
