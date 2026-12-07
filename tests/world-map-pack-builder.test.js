'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const { parsePgm, buildMapPack } = require('../scripts/build-world-map-pack');

function makePgm(width, height, maxValue, samples) {
  const header = Buffer.from('P5\n' + width + ' ' + height + '\n' + maxValue + '\n', 'ascii');
  const bytesPerSample = maxValue < 256 ? 1 : 2;
  const pixels = Buffer.alloc(samples.length * bytesPerSample);
  samples.forEach((sample, index) => {
    if (bytesPerSample === 1) pixels[index] = sample;
    else pixels.writeUInt16BE(sample, index * 2);
  });
  return Buffer.concat([header, pixels]);
}

const options = {
  regionId: 'lagos-test', countryCode: 'ng', source: 'Test DEM',
  attribution: 'Test attribution', minElevation: '2', maxElevation: '102',
  sizeX: '3200', sizeZ: '3200', originLat: '6.52', originLon: '3.37',
  terrainOriginX: '-500', terrainOriginZ: '-700'
};

test('PGM reader decodes 16-bit big-endian DEM samples', () => {
  const pgm = parsePgm(makePgm(33, 33, 65535, Array.from({ length: 1089 }, (_, i) => i * 60)));
  assert.equal(pgm.width, 33);
  assert.equal(pgm.maxValue, 65535);
  assert.equal(pgm.samples[1088], 65280);
});

test('map pack builder creates normalized terrain and preserves absolute base elevation', () => {
  const samples = Array.from({ length: 1089 }, (_, i) => i === 0 ? 0 : 65535);
  const document = buildMapPack(parsePgm(makePgm(33, 33, 65535, samples)), options);
  assert.equal(document.terrain.resolution, 33);
  assert.equal(document.terrain.baseElevation, 2);
  assert.equal(document.terrain.size.y, 100);
  assert.deepEqual(document.terrain.origin, { x: -500, y: -700 });
  assert.equal(document.terrain.heights[0], 1);
  assert.equal(document.terrain.heights[1056], 0);
  assert.equal(document.countryCode, 'NG');
});

test('map pack builder rejects unsupported dimensions, incomplete metadata and invalid coordinates', () => {
  const badSize = parsePgm(makePgm(32, 32, 255, Array(1024).fill(0)));
  assert.throws(() => buildMapPack(badSize, options), /2\^n \+ 1/);
  const pgm = parsePgm(makePgm(33, 33, 255, Array(1089).fill(0)));
  assert.throws(() => buildMapPack(pgm, { ...options, attribution: '' }), /attribution/);
  assert.throws(() => buildMapPack(pgm, { ...options, originLat: '91' }), /finite and valid/);
});


test('map pack builder preserves OSM features when terrain and feature origins match', () => {
  const pgm = parsePgm(makePgm(33, 33, 255, Array(1089).fill(127)));
  const feature = { kind: 'road', name: 'Test Road', points: [{ x: 0, y: 0 }, { x: 10, y: 10 }] };
  const document = buildMapPack(pgm, { ...options, features: [feature] });
  assert.deepEqual(document.features, [feature]);
});
