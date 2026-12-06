'use strict';

// Deterministic world-cell addressing shared by region streaming systems.
// This module describes cell coordinates; it does not load map assets or claim
// that region terrain/building packs have been authored.

const CELL_SIZE_METERS = 256;
const DEFAULT_STREAM_RADIUS = 2;
const MAX_STREAM_RADIUS = 4;
const MAX_ACTIVE_CELLS = (DEFAULT_STREAM_RADIUS * 2 + 1) ** 2;

function assertFiniteNumber(value, label) {
  if (typeof value !== 'number' || !Number.isFinite(value)) {
    throw new TypeError(label + ' must be a finite number');
  }
}

function assertCellSize(cellSize) {
  if (typeof cellSize !== 'number' || !Number.isFinite(cellSize) || cellSize <= 0) {
    throw new RangeError('cellSize must be a positive finite number');
  }
}

function getCellForPosition(x, z, cellSize = CELL_SIZE_METERS) {
  assertFiniteNumber(x, 'x');
  assertFiniteNumber(z, 'z');
  assertCellSize(cellSize);
  const cellX = Math.floor(x / cellSize);
  const cellZ = Math.floor(z / cellSize);
  return Object.freeze({ cellX, cellZ, id: cellX + ':' + cellZ });
}

function getCellBounds(cellX, cellZ, cellSize = CELL_SIZE_METERS) {
  assertFiniteNumber(cellX, 'cellX');
  assertFiniteNumber(cellZ, 'cellZ');
  assertCellSize(cellSize);
  if (!Number.isInteger(cellX) || !Number.isInteger(cellZ)) {
    throw new TypeError('cell coordinates must be integers');
  }
  const minX = cellX * cellSize;
  const minZ = cellZ * cellSize;
  return Object.freeze({
    minX,
    minZ,
    maxX: minX + cellSize,
    maxZ: minZ + cellSize
  });
}

function getCellNeighborhood(centerX, centerZ, radius = DEFAULT_STREAM_RADIUS) {
  if (!Number.isInteger(centerX) || !Number.isInteger(centerZ)) {
    throw new TypeError('center cell coordinates must be integers');
  }
  if (!Number.isInteger(radius) || radius < 0 || radius > MAX_STREAM_RADIUS) {
    throw new RangeError('radius must be an integer from 0 to ' + MAX_STREAM_RADIUS);
  }
  const cells = [];
  for (let x = centerX - radius; x <= centerX + radius; x += 1) {
    for (let z = centerZ - radius; z <= centerZ + radius; z += 1) {
      cells.push(Object.freeze({
        cellX: x,
        cellZ: z,
        id: x + ':' + z,
        distanceSquared: (x - centerX) ** 2 + (z - centerZ) ** 2
      }));
    }
  }
  cells.sort((a, b) =>
    a.distanceSquared - b.distanceSquared ||
    a.cellX - b.cellX ||
    a.cellZ - b.cellZ
  );
  return cells;
}

module.exports = Object.freeze({
  CELL_SIZE_METERS,
  DEFAULT_STREAM_RADIUS,
  MAX_STREAM_RADIUS,
  MAX_ACTIVE_CELLS,
  getCellForPosition,
  getCellBounds,
  getCellNeighborhood
});
