import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const scriptDir = path.dirname(fileURLToPath(import.meta.url));
const hostRoot = path.resolve(scriptDir, '..');
const frontendRoot = path.resolve(hostRoot, '..');
const buildTarget = process.env.VERCEL_ENV === 'production' ? 'prod' : 'dev';

const apps = [
  {
    name: 'user-management-app',
    root: path.join(frontendRoot, 'user-management-app'),
    outputPath: path.join(frontendRoot, 'user-management-app', 'dist', 'user-management-app'),
    hostOutputPath: path.join(hostRoot, 'dist', 'mf-host', 'user-management-app'),
  },
  {
    name: 'client-application',
    root: path.join(frontendRoot, 'client-application'),
    outputPath: path.join(frontendRoot, 'client-application', 'dist', 'client-application'),
    hostOutputPath: path.join(hostRoot, 'dist', 'mf-host', 'client-application'),
  },
  {
    name: 'mf-host',
    root: hostRoot,
    outputPath: path.join(hostRoot, 'dist', 'mf-host'),
  },
];

function runNpm(args, cwd) {
  console.log(`\n========================================`);
  console.log(`Running: npm ${args.join(' ')}`);
  console.log(`Working directory: ${cwd}`);
  console.log(`========================================\n`);

  try {
    if (process.platform === 'win32') {
      execFileSync('cmd.exe', ['/d', '/s', '/c', 'npm.cmd', ...args], {
        cwd,
        stdio: 'inherit',
      });

      return;
    }

    execFileSync('npm', args, {
      cwd,
      stdio: 'inherit',
    });
  } catch (error) {
    console.error(`\n❌ FAILED: npm ${args.join(' ')}`);
    console.error(`❌ DIRECTORY: ${cwd}`);
    throw error;
  }
}

function ensureDependencies(app) {
  const nodeModulesPath = path.join(app.root, 'node_modules');

  if (!existsSync(nodeModulesPath)) {
    runNpm(['ci', '--legacy-peer-deps'], app.root);
  }
}

for (const app of apps) {
  console.log(`\n\n🚀 BUILDING APP: ${app.name}`);
  console.log(`📁 ROOT: ${app.root}`);
  console.log(`🎯 TARGET: build:${buildTarget}\n`);

  ensureDependencies(app);

  runNpm(
    ['run', `build:${buildTarget}`],
    app.root
  );

  console.log(`\n✅ BUILD SUCCESS: ${app.name}\n`);
}

for (const app of apps.filter(currentApp => currentApp.hostOutputPath)) {
  rmSync(app.hostOutputPath, { recursive: true, force: true });
  mkdirSync(app.hostOutputPath, { recursive: true });
  cpSync(app.outputPath, app.hostOutputPath, { recursive: true });
}