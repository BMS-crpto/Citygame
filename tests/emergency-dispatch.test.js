'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const { createEmergencyDispatch, ARRIVAL_MS } = require('../lib/emergency-dispatch');

test('dispatch rejects invalid services and incomplete incidents', () => {
  const dispatch = createEmergencyDispatch();
  assert.equal(dispatch.request({ room: 'CITY1', type: 'fire', subjectId: 1 }), null);
  assert.equal(dispatch.request({ room: 'CITY1', type: 'police' }), null);
});

test('police and ambulance calls arrive after their configured response windows', () => {
  const dispatch = createEmergencyDispatch();
  const police = dispatch.request({ room: 'CITY1', type: 'police', subjectId: 7, x: 10, z: 20, now: 1000 });
  const ambulance = dispatch.request({ room: 'CITY1', type: 'ambulance', subjectId: 8, x: 2, z: 3, now: 1000 });
  assert.equal(police.arrivalAt, 1000 + ARRIVAL_MS.police);
  assert.equal(ambulance.arrivalAt, 1000 + ARRIVAL_MS.ambulance);
  assert.equal(dispatch.process(1000 + ARRIVAL_MS.police - 1).length, 0);
  const arrived = dispatch.process(1000 + ARRIVAL_MS.ambulance);
  assert.deepEqual(arrived.map(event => event.type), ['police', 'ambulance']);
});

test('duplicate calls for the same player are rate limited per service', () => {
  const dispatch = createEmergencyDispatch();
  assert.ok(dispatch.request({ room: 'CITY1', type: 'police', subjectId: 7, now: 1000 }));
  assert.equal(dispatch.request({ room: 'CITY1', type: 'police', subjectId: 7, now: 2000 }), null);
  assert.ok(dispatch.request({ room: 'CITY1', type: 'ambulance', subjectId: 7, now: 2000 }));
});

test('calls are isolated by room and subject', () => {
  const dispatch = createEmergencyDispatch();
  dispatch.request({ room: 'CITY1', type: 'ambulance', subjectId: 7, now: 1000 });
  assert.equal(dispatch.snapshot('CITY2').length, 0);
  assert.equal(dispatch.snapshot('CITY1').length, 1);
});
