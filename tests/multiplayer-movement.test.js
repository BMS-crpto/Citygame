const { test } = require('node:test');
const assert = require('node:assert/strict');
const { applyPlayerMovement } = require('../lib/multiplayer-movement');

test('accepts normal walking movement and normalizes rotation', () => {
  const player = { x: 0, z: 0, lastMoveAt: 1000, car: -1 };
  assert.equal(applyPlayerMovement(player, { x: 1, z: 0, ry: 7, moving: true }, 1200), true);
  assert.ok(player.x > 0 && player.x <= 3.2);
  assert.ok(player.ry >= -Math.PI && player.ry <= Math.PI);
  assert.equal(player.moving, true);
});

test('clamps impossible foot movement instead of trusting client teleport coordinates', () => {
  const player = { x: 0, z: 0, lastMoveAt: 1000, car: -1 };
  assert.equal(applyPlayerMovement(player, { x: 500, z: 0, ry: 0, moving: true }, 1100), true);
  assert.ok(player.x < 3 && player.x > 0);
});

test('allows a higher but bounded vehicle movement speed', () => {
  const player = { x: 0, z: 0, lastMoveAt: 1000, car: 2 };
  assert.equal(applyPlayerMovement(player, { x: 30, z: 0, ry: 0, moving: true }, 1500), true);
  assert.ok(player.x > 20 && player.x < 40);
});

test('rejects non-finite and out-of-world coordinates without changing state', () => {
  const player = { x: 4, z: 5, ry: 0.5, lastMoveAt: 1000, car: -1 };
  assert.equal(applyPlayerMovement(player, { x: NaN, z: 2, ry: 0, moving: true }, 1100), false);
  assert.equal(applyPlayerMovement(player, { x: 3000, z: 2, ry: 0, moving: true }, 1100), false);
  assert.deepEqual([player.x, player.z, player.ry], [4, 5, 0.5]);
});

test('keeps server teleports bounded on the next client update', () => {
  const player = { x: 100, z: 100, lastMoveAt: 5000, car: -1 };
  assert.equal(applyPlayerMovement(player, { x: 1000, z: 1000, ry: 0, moving: true }, 5100), true);
  assert.ok(Math.hypot(player.x - 100, player.z - 100) < 3);
});
