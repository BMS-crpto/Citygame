'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const countries = require('../lib/world-countries');

test('global catalogue contains the 195-country convention', () => {
  assert.equal(countries.COUNTRY_COUNT, 195);
  assert.equal(countries.listCountries().length, 195);
});

test('country identifiers are unique and valid ISO alpha-2/alpha-3 codes', () => {
  const all = countries.listCountries();
  assert.equal(new Set(all.map(country => country.code)).size, 195);
  assert.equal(new Set(all.map(country => country.iso3)).size, 195);
  for (const country of all) {
    assert.match(country.code, /^[A-Z]{2}$/);
    assert.match(country.iso3, /^[A-Z]{3}$/);
    assert.ok(country.name);
    assert.ok(country.region);
  }
});

test('Nigeria, United States, Canada and Australia resolve by ISO alpha-2 code', () => {
  assert.equal(countries.getCountry('ng').name, 'Nigeria');
  assert.equal(countries.getCountry('US').name, 'United States');
  assert.equal(countries.getCountry('CA').name, 'Canada');
  assert.equal(countries.getCountry('AU').name, 'Australia');
});

test('regional and text filters are case-insensitive', () => {
  assert.ok(countries.listCountries({ region: 'africa' }).some(country => country.code === 'NG'));
  assert.deepEqual(countries.listCountries({ search: 'nigeria' }).map(country => country.code), ['NG']);
  assert.deepEqual(countries.listCountries({ search: 'Canada' }).map(country => country.code), ['CA']);
});

test('invalid country identifiers return null', () => {
  assert.equal(countries.getCountry('../server.js'), null);
  assert.equal(countries.getCountry(null), null);
});
