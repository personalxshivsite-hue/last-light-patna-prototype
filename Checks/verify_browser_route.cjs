// Usage: node Checks/verify_browser_route.cjs /path/to/1.10.3/patna-npc-auto-lanes.js
// Uses canonical authored source only for fixture verification. No packages/network.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const lanes=require(path.resolve(process.argv[2]));const r=lanes.paths.find(x=>x.id==='junction-golghar');
const cs=fs.readFileSync(path.join(__dirname,'../Assets/LastLight/PassengerLane.cs'),'utf8');
const repoPts=[...cs.split('Point[] Points = {')[1].split('};')[0].matchAll(/new Point\((-?[\d.]+)f,(-?[\d.]+)f\)/g)].map(m=>[+m[1],+m[2]]);
const origin=lanes.stops.junction.position,convert=p=>[+(p.z-origin.z).toFixed(2),+(p.x-origin.x+6.35).toFixed(2)];
assert.deepEqual(repoPts,[r.segments[0].a,...r.segments.map(s=>s.b)].map(convert)); assert.equal(r.fare,52);
const ex=cs.match(/Exit = new Point\((-?[\d.]+)f,(-?[\d.]+)f\)/);assert.deepEqual([+ex[1],+ex[2]],convert(lanes.stops.golghar.walk));
assert.equal(lanes.clearance(r),null);
console.log(repoPts.length+' authored points, destination exit, Rs 52 fare and baseline vehicle corridor match web 1.10.3. Native physics not covered.');
