'use strict';

const fs = require('node:fs');
const path = require('node:path');

function readToken(buffer, state) {
  while (state.offset < buffer.length) {
    const value = buffer[state.offset];
    if (value === 35) {
      while (state.offset < buffer.length && buffer[state.offset] !== 10 && buffer[state.offset] !== 13) state.offset++;
    } else if (value === 9 || value === 10 || value === 13 || value === 32) {
      state.offset++;
    } else {
      break;
    }
  }
  const start = state.offset;
  while (state.offset < buffer.length) {
    const value = buffer[state.offset];
    if (value === 35 || value === 9 || value === 10 || value === 13 || value === 32) break;
    state.offset++;
  }
  if (start === state.offset) throw new Error('Unexpected end of PGM header.');
  return buffer.toString('ascii', start, state.offset);
}

function parsePgm(buffer) {
  if (!Buffer.isBuffer(buffer)) throw new TypeError('PGM input must be a Buffer.');
  const state = { offset: 0 };
  if (readToken(buffer, state) !== 'P5') throw new Error('Only binary PGM (P5) files are supported.');
  const width = Number(readToken(buffer, state));
  const height = Number(readToken(buffer, state));
  const maxValue = Number(readToken(buffer, state));
  if (!Number.isInteger(width) || !Number.isInteger(height) || width < 1 || height < 1 ||
      !Number.isInteger(maxValue) || maxValue < 1 || maxValue > 65535) {
    throw new Error('PGM dimensions or maximum sample value are invalid.');
  }

  // Consume the single header/data separator (including a Windows CRLF pair).
  if (buffer[state.offset] === 13 && buffer[state.offset + 1] === 10) state.offset += 2;
  else if ([9, 10, 13, 32].includes(buffer[state.offset])) state.offset++;
  else throw new Error('PGM header is missing its data separator.');

  const bytesPerSample = maxValue < 256 ? 1 : 2;
  const expectedBytes = width * height * bytesPerSample;
  if (buffer.length - state.offset !== expectedBytes)
    throw new Error('PGM pixel payload length does not match its dimensions.');

  const samples = new Uint16Array(width * height);
  for (let i = 0; i < samples.length; i++) {
    const offset = state.offset + i * bytesPerSample;
    samples[i] = bytesPerSample === 1 ? buffer[offset] : buffer.readUInt16BE(offset);
    if (samples[i] > maxValue) throw new Error('PGM sample exceeds the declared maximum value.');
  }
  return { width, height, maxValue, samples };
}

function buildMapPack(pgm, options) {
  const resolution = pgm.width;
  if (pgm.width !== pgm.height || resolution < 33 || resolution > 513 ||
      ((resolution - 1) & (resolution - 2)) !== 0) {
    throw new Error('DEM must be a square 2^n + 1 heightmap between 33 and 513 samples per side.');
  }
  const required = ['regionId', 'countryCode', 'source', 'attribution'];
  for (const key of required) {
    if (!options[key] || !String(options[key]).trim()) throw new Error('Missing required option: ' + key);
  }
  const minElevation = Number(options.minElevation);
  const maxElevation = Number(options.maxElevation);
  const sizeX = Number(options.sizeX);
  const sizeZ = Number(options.sizeZ);
  const originLat = Number(options.originLat);
  const originLon = Number(options.originLon);
  const terrainOriginX = Number(options.terrainOriginX || 0);
  const terrainOriginZ = Number(options.terrainOriginZ || 0);
  const values = [minElevation, maxElevation, sizeX, sizeZ, originLat, originLon, terrainOriginX, terrainOriginZ];
  if (!values.every(Number.isFinite) || Math.abs(minElevation) > 100000 || Math.abs(maxElevation) > 100000 ||
      maxElevation <= minElevation || maxElevation - minElevation > 100000 ||
      sizeX <= 0 || sizeZ <= 0 || sizeX > 1000000 || sizeZ > 1000000 ||
      originLat < -90 || originLat > 90 || originLon < -180 || originLon > 180)
    throw new Error('Elevation range, world dimensions and origin coordinates must be finite and valid.');

  const heights = new Array(resolution * resolution);
  const flipY = options.flipY !== false;
  for (let z = 0; z < resolution; z++) {
    const sourceZ = flipY ? resolution - 1 - z : z;
    for (let x = 0; x < resolution; x++) {
      const sample = pgm.samples[sourceZ * resolution + x];
      heights[z * resolution + x] = Number((sample / pgm.maxValue).toFixed(6));
    }
  }

  return {
    regionId: String(options.regionId),
    countryCode: String(options.countryCode).toUpperCase(),
    source: String(options.source),
    attribution: String(options.attribution),
    originLat,
    originLon,
    terrain: {
      resolution,
      size: { x: sizeX, y: maxElevation - minElevation, z: sizeZ },
      baseElevation: minElevation,
      origin: { x: terrainOriginX, y: terrainOriginZ },
      heights
    },
    features: Array.isArray(options.features) ? options.features : []
  };
}

function parseArgs(argv) {
  const options = { flipY: true };
  for (let i = 0; i < argv.length; i++) {
    const arg = argv[i];
    if (arg === '--keep-row-order') {
      options.flipY = false;
      continue;
    }
    if (!arg.startsWith('--') || i + 1 >= argv.length)
      throw new Error('Arguments must use --name value pairs.');
    options[arg.slice(2)] = argv[++i];
  }
  return options;
}

function main(argv) {
  const options = parseArgs(argv);
  if (!options.input || !options.output)
    throw new Error('Usage: node scripts/build-world-map-pack.js --input terrain.pgm --output LagosMapData.json --regionId lagos --countryCode NG --source "Copernicus DEM GLO-90" --attribution "Copernicus DEM / Open-Meteo" --minElevation 0 --maxElevation 100 --sizeX 4608 --sizeZ 4608 --originLat 6.5244 --originLon 3.3792 --terrainOriginX MIN_X --terrainOriginZ MIN_Z [--features OSMMapData.json]');
  const input = path.resolve(options.input);
  const output = path.resolve(options.output);
  const pgm = parsePgm(fs.readFileSync(input));
  if (options.features) {
    const featureDocument = JSON.parse(fs.readFileSync(path.resolve(options.features), 'utf8'));
    if (!featureDocument || !Array.isArray(featureDocument.features))
      throw new Error('--features must point to an OSM map JSON document with a features array.');
    const featureOriginLat = Number(featureDocument.originLat);
    const featureOriginLon = Number(featureDocument.originLon);
    if (!Number.isFinite(featureOriginLat) || !Number.isFinite(featureOriginLon) ||
        Math.abs(featureOriginLat - Number(options.originLat)) > 0.000001 ||
        Math.abs(featureOriginLon - Number(options.originLon)) > 0.000001)
      throw new Error('Terrain and OSM features must use the same originLat/originLon.');
    options.features = featureDocument.features;
  }
  const document = buildMapPack(pgm, options);
  fs.mkdirSync(path.dirname(output), { recursive: true });
  fs.writeFileSync(output, JSON.stringify(document));
  process.stdout.write('Created ' + output + ' (' + document.terrain.resolution + 'x' +
    document.terrain.resolution + ', ' + document.terrain.heights.length +
    ' normalized DEM samples).\n');
}

if (require.main === module) {
  try { main(process.argv.slice(2)); }
  catch (error) {
    process.stderr.write(error.message + '\n');
    process.exitCode = 1;
  }
}

module.exports = { parsePgm, buildMapPack, parseArgs };
