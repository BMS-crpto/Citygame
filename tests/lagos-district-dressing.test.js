'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..');
const html = fs.readFileSync(path.join(root, 'public/index.html'), 'utf8');
const streets = fs.readFileSync(path.join(root, 'public', 'citygame-lagos-streets.js'), 'utf8');

test('the live browser entry point uses the established Lagos street system only', () => {
  assert.match(html, /<script src="\/citygame-lagos-streets\.js/);
  assert.doesNotMatch(html, /lagos-district-dressing\.js/);
});

test('the live street system owns streetlights, shelters and district signs', () => {
  assert.match(streets, /streetLights/);
  assert.match(streets, /busShelters/);
  assert.match(streets, /districtSigns/);
});

test('vehicle handling has per-class tuning, progressive throttle and braking', () => {
  assert.match(html, /let accel=13,brake=20,drag=0\.58/);
  assert.match(html, /tune\.brake/);
  assert.match(html, /Math\.exp\(-tune\.drag\*dt\)/);
  assert.match(html, /speedFactor=Math\.min\(1,Math\.abs\(speed\)\/12\)/);
});
