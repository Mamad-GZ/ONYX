# Security Policy

## Reporting a Vulnerability

**Do not open a public issue for security vulnerabilities.**

Instead, report them privately through GitHub's security features:

1. Navigate to **Security ▸ Report a vulnerability** on this repository.
2. Include the following in your report:
   - The affected component and its function.
   - The impact of the vulnerability (what an attacker could do).
   - A clear description of the issue.
   - Steps to reproduce, if possible.
   - Any proof-of-concept code (optional but appreciated).

## Security Updates

- Security fixes are released on a scheduled basis.
- Critical security fixes may be released as out-of-band patches if delayed release is not feasible.
- All security releases include a signed update feed (`latest.json` + signature) so the in-app updater can verify and apply the fix automatically.
- Security advisories are published on GitHub when a release has public impact.

## Verification & Integrity

- Every release asset (`ONYX-Installer-x64.exe`) is accompanied by a signed update manifest (`updates/latest.json`).
- The in-app updater verifies the **RSA PKCS#1 v1.5 / SHA-256 signature** of the manifest **before** parsing any fields.
- After signature verification, the updater checks:
  - The asset **URL** is reachable (HEAD request, then minimal GET+Range fallback).
  - The **SHA-256 hash** of the downloaded asset matches the manifest.
  - The **file size** matches the manifest exactly.
- If any check fails, the update is **fail-closed**: `Phase.Failed` is shown, and the update is never applied.

## Dependencies

ONYX depends on several third-party components, each with its own security policy:

| Dependency | Version | Security Policy |
|---|---|---|
| PawnIO 2.2 | 2.2+ | Official signed installer, downloaded by the ONYX installer at install time with SHA-256 and Authenticode verification |
| Microsoft .NET 8 | 8.0.x | The ONYX app is self-contained; the helper and relay use the machine-wide x64 Desktop Runtime installed by the ONYX installer. Managed by Microsoft. |
| WebView2 SDK | Evergreen | Managed by Microsoft Edge |
| FFmpeg | Installed by setup | Official build from GyanD/gyan.dev; license: LGPL/GPL |

If you discover a vulnerability in any third-party component used by ONYX, report it to the component's maintainers **and** to the ONYX maintainers so they can update the pinned dependency in the next build.

## General Security Hygiene

- Always run the latest version of ONYX to receive the most recent security fixes.
- The updater's signed-feed architecture ensures that even if `updates/latest.json` is compromised, a forged manifest cannot be applied: ONYX only trusts manifests signed by the RSA private key, which is never in the repository or the shipped binaries. Only the matching **public** key is compiled into ONYX; the private key is kept in GitHub repository secrets and used only by the release workflow.
- ONYX runs with elevated privileges (Administrator) because it drives privileged hardware APIs (GPU control, RGB, SMBus/RGB, firewall rules). Keep Administrator access secure.
- If you suspect the update feed or any downloaded asset has been tampered with, verify the release assets' SHA-256 hashes manually and contact the maintainers.