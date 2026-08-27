// The original audit reproducer intentionally demonstrated defects that have
// since been fixed. Keep this entry point useful: it now runs the maintained
// regression suite, while the original observations remain in ANALYSE-*.md.
const { spawnSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const nakama = path.join(root, 'Codebereich', 'GustavosGame.Nakama');
const tests = fs.readdirSync(path.join(nakama, 'tests')).filter((file) => file.endsWith('.test.cjs')).map((file) => path.join('tests', file));
const result = spawnSync(process.execPath, ['--test', ...tests], { cwd: nakama, stdio: 'inherit' });
process.exitCode = result.status === null ? 1 : result.status;
