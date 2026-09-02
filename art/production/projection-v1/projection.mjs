// Unity camera Euler(30, -45, 0), orthographic; SVG/image y points down.
// This draws calibration diagrams only. It never modifies concept images.
export const FRAME = Object.freeze({ width: 1024, height: 1024, pixelsPerUnit: 112, anchor: [512,768] });

export function project(point) {
  if (!Array.isArray(point) || point.length !== 3 || !point.every(Number.isFinite))
    throw new TypeError('Expected three finite world coordinates');
  const [x,y,z]=point;
  return [(x+z)*Math.SQRT1_2, (x-z)*Math.SQRT1_2/2-y*Math.sqrt(3)/2];
}
export function footprintCorners(width,depth) {
  if (![width,depth].every(v=>Number.isFinite(v)&&v>0))
    throw new RangeError('Footprint dimensions must be positive and finite');
  return [[-width/2,0,-depth/2],[width/2,0,-depth/2],
    [width/2,0,depth/2],[-width/2,0,depth/2]].map(project);
}
export function drawGuide(width,depth,height=2) {
  footprintCorners(width,depth);
  if (!Number.isFinite(height)||height<=0) throw new RangeError('Invalid height');
  const pixel=p=>project(p).map((v,i)=>FRAME.anchor[i]+v*FRAME.pixelsPerUnit);
  const line=(a,b,cls)=>{const p=pixel(a),q=pixel(b);
    return `<line x1="${p[0].toFixed(6)}" y1="${p[1].toFixed(6)}" x2="${q[0].toFixed(6)}" y2="${q[1].toFixed(6)}" class="${cls}"/>`;};
  const lines=[];
  for(let i=0;i<=Math.floor(width);i++)
    lines.push(line([-width/2+i,0,-depth/2],[-width/2+i,0,depth/2],'grid'));
  for(let i=0;i<=Math.floor(depth);i++)
    lines.push(line([-width/2,0,-depth/2+i],[width/2,0,-depth/2+i],'grid'));
  const base=[[-width/2,0,-depth/2],[width/2,0,-depth/2],[width/2,0,depth/2],[-width/2,0,depth/2]];
  base.forEach((p,i)=>lines.push(line(p,base[(i+1)%4],'boundary')));
  // Proposed main mass envelope: 82% of plot on each ground axis.
  const mass=base.map(([x,y,z])=>[x*.82,y,z*.82]);
  mass.forEach((p,i)=>{const q=mass[(i+1)%4],top=[p[0],height,p[2]];
    lines.push(line(p,top,'mass'),line(top,[q[0],height,q[2]],'mass'));});
  lines.push(line([0,0,0],[1,0,0],'x'),line([0,0,0],[0,0,1],'z'),line([0,0,0],[0,height,0],'up'));
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024" width="1024" height="1024" data-pixels-per-unit="112" role="img" aria-label="Projektionslehre ${width} mal ${depth}; Hoehenbudget ${height}">
  <style>.grid{stroke:#365065;stroke-width:2}.boundary{stroke:#84b9db;stroke-width:4}.mass{stroke:#dbb074;stroke-width:3;stroke-dasharray:12 8}.x{stroke:#e77e70;stroke-width:5}.z{stroke:#7acf9c;stroke-width:5}.up{stroke:#e7bc78;stroke-width:4}</style>
  ${lines.join('\n')}
  <circle cx="512" cy="768" r="7" fill="#ffffff"/>
  </svg>`;
}
