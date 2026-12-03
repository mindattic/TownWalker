---
description: Retired (MAT-T550) - use /release to build and deploy an app locally, /publish to put a website or mod online.
argument-hint: "(retired: see /release and /publish)"
allowed-tools: Read, Bash, PowerShell
---

`/deploy` is retired (MAT-T550). Tell the user in one line, then do what they meant: building and deploying this
repo's app on this machine is `/release` (the global command; for TownWalker it runs `run.ps1 -Redeploy`, one flat
Release player in `<Release folder>\TownWalker\`, with the same arguments); putting a website or a mod online is
`/publish`.
