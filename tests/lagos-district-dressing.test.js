'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..');
const html = fs.readFileSync(path.join(root, 'public/index.html'), 'utf8');
const dressing = fs.readFileSync(path.join(root, 'public/lagos-district-dressing.js'), 'utf8');

test('Lagos district dressing is loaded by the live browser entry point', () => {
  assert.match(html, /<script src="\/lagos-district-dressing\.js\?v=1"><\/script>/);
});

test('Lagos dressing is idempotent and waits for the shared Three.js scene', () => {
  assert.match(dressing, /lagosDressingApplied/);
  assert.match(dressing, /window\.scene/);
  assert.match(dressing, /MAX_WAIT/);
});

test('Lagos street dressing covers the five existing districts', () => {
  for (const name of ['VI / EKO', 'LEKKI', 'IKEJA', 'SURULERE', 'MAINLAND MARKET']) {
    assert.ok(dressing.includes(name), 'missing district dressing for ' + name);
  }
});

test('repeated street props use instanced meshes for mobile draw-call control', () => {
  assert.match(dressing, /new THREE\.InstancedMesh/);
  assert.match(dressing, /function instanced/);
  assert.match(dressing, /street locations/);
});
