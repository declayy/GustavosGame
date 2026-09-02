import test from 'node:test';
import assert from 'node:assert/strict';
import { project, footprintCorners, drawGuide } from './projection.mjs';

const near = (a,b) => assert.ok(Math.abs(a-b)<1e-9, `${a} != ${b}`);
test('ground edges follow Unity pitch30 yaw-45 at both axis slopes', () => {
  const [x,y]=project([1,0,0]); near(x,Math.SQRT1_2); near(y,Math.SQRT1_2/2);
  const [zx,zy]=project([0,0,1]); near(zx,Math.SQRT1_2); near(zy,-Math.SQRT1_2/2);
  near(y/x,0.5); near(zy/zx,-0.5);
});
test('world height is vertical and camera forward projects to zero', () => {
  const [x,y]=project([0,1,0]); near(x,0); near(y,-Math.sqrt(3)/2);
  const [fx,fy]=project([-Math.sqrt(3/8),-0.5,Math.sqrt(3/8)]); near(fx,0); near(fy,0);
});
test('4x4 plot is exactly twice the projected 2x2 width, no auto fit', () => {
  const width = c => Math.max(...c.map(p=>p[0]))-Math.min(...c.map(p=>p[0]));
  near(width(footprintCorners(4,4))/width(footprintCorners(2,2)),2);
  near(width(footprintCorners(2,3)),5*Math.SQRT1_2);
});
test('the center anchor is identical for all footprints', () => {
  for (const [w,d] of [[4,4],[3,3],[2,2],[2,3],[1,1]]) {
    const guide=drawGuide(w,d);
    assert.ok(guide.includes('cx="512" cy="768"'));
    assert.ok(guide.includes('viewBox="0 0 1024 1024"'));
    assert.ok(guide.includes('data-pixels-per-unit="112"'));
  }
});
test('projection rejects invalid dimensions and non-finite coordinates', () => {
  assert.throws(()=>project([NaN,0,0]));
  assert.throws(()=>footprintCorners(0,2));
  assert.throws(()=>footprintCorners(2,Infinity));
});
