// Text-level guards for the Unity client. These are NOT a C# compile.
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');

const assets = path.join(__dirname, '..', 'unity', 'Assets');
const sources = fs.readdirSync(assets, { recursive: true })
  .filter((file) => file.endsWith('.cs'))
  .map((file) => [file, fs.readFileSync(path.join(assets, file), 'utf8')
    .replace(/\/\/[^\n]*|\/\*[\s\S]*?\*\/|"(?:\\.|[^"\\\n])*"|'(?:\\.|[^'\\\n])'/g, '')]);

test('Unity C# has balanced braces and parentheses', () => {
  for (const [file, code] of sources) {
    for (const [open, close] of ['{}', '()']) {
      assert.equal(code.split(open).length, code.split(close).length, `${file}: unbalanced ${open}${close}`);
    }
  }
});

test('Unity C# has no literal escape sequences outside strings', () => {
  for (const [file, code] of sources) assert.doesNotMatch(code, /\\[nrt]/, file);
});
