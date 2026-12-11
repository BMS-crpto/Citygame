'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const streaming = require('../lib/world-streaming');

test('world positions map deterministically to 256m cells, including negative coordinates', () => {
  assert.deepEqual(streaming.getCellForPosition(0, 0), { cellX: 0, cellZ: 0, id: '0:0' });
  assert.deepEqual(streaming.getCellForPosition(255.99, 256), { cellX: 0, cellZ: 1, id: '0:1' });
  assert.deepEqual(streaming.getCellForPosition(-0.01, -256), { cellX: -1, cellZ: -1, id: '-1:-1' });
});

test('cell bounds are half-open coordinate ranges with exact size', () => {
  assert.deepEqual(streaming.getCellBounds(-1, 2), {
    minX: -256, minZ: 512, maxX: 0, maxZ: 768
  });
});

test('default mobile streaming neighborhood is 25 deterministic cells, nearest first', () => {
  const cells = streaming.getCellNeighborhood(0, 0);
  assert.equal(cells.length, 25);
  assert.equal(cells[0].id, '0:0');
  assert.equal(new Set(cells.map(cell => cell.id)).size, 25);
  assert.equal(cells.at(-1).distanceSquared, 8);
  assert.equal(streaming.MAX_ACTIVE_CELLS, 25);
});

test('stream radius is bounded and malformed coordinates are rejected', () => {
  assert.throws(() => streaming.getCellForPosition(Infinity, 0), /finite number/);
  assert.throws(() => streaming.getCellBounds(0.5, 0), /integers/);
  assert.throws(() => streaming.getCellNeighborhood(0, 0, 5), /radius/);
  assert.throws(() => streaming.getCellNeighborhood(0.5, 0), /integers/);
});
