# Git Setup & Workflow Guide (Pure .NET)

## Quick Start

### First Time Setup
```bash
# Initialize git repository
git init

# Add all files
git add .

# Create initial commit
git commit -m "chore: initial commit - Phase 0 complete (project setup)"

# Add remote (replace with your GitHub repo URL)
git remote add origin https://github.com/YOUR_USERNAME/personal-hub-maui.git

# Push to GitHub (create main if needed)
git branch -M main
git push -u origin main
```

---

## Common .NET Commands (Use these)

```bash
# Restore NuGet packages
dotnet restore MauiApp1/MauiApp1.csproj

# Build (Debug)
dotnet build MauiApp1/MauiApp1.csproj

# Build & Run on Android emulator
dotnet build -t:Run -f net9.0-android MauiApp1/MauiApp1.csproj

# Build Release packages
# Android
dotnet build -c Release -f net9.0-android MauiApp1/MauiApp1.csproj
# iOS (Mac only)
dotnet build -c Release -f net9.0-ios MauiApp1/MauiApp1.csproj
# Mac Catalyst (Mac only)
dotnet build -c Release -f net9.0-maccatalyst MauiApp1/MauiApp1.csproj

# Clean build artifacts
dotnet clean MauiApp1/MauiApp1.csproj

# Format code (uses .editorconfig)
dotnet format MauiApp1/MauiApp1.csproj

# Verify formatting (no changes)
dotnet format MauiApp1/MauiApp1.csproj --verify-no-changes
```

---

## Commit Convention

Following Conventional Commits:

```
<type>(<scope>): <description>
```

- feat: New feature
- fix: Bug fix
- docs: Documentation
- style: Formatting only
- refactor: Code restructure
- test: Tests
- chore: Maintenance

Examples:
```bash
git commit -m "feat(phase-0): complete project setup and foundation"
git commit -m "feat(tasks): implement task repository"
git commit -m "docs: update IMPLEMENTATION_STATUS for Phase 1"
```

---

## Recommended Workflow

```bash
# 1) Pull latest
git pull origin main

# 2) Optional: create a feature branch for larger features
git checkout -b feat/phase-1-tasks

# 3) Make changes, then stage
git add .

# 4) Commit with a meaningful message
git commit -m "feat(tasks): add TodoTask model and repository"

# 5) Push changes
git push origin main
# or, if on a feature branch:
git push origin feat/phase-1-tasks
```

---

## Phase Completion Tagging (Optional)

```bash
# Tag a phase completion
git tag -a v0.1-phase0 -m "Phase 0: Project Setup Complete"

# Push tags
git push origin --tags
```

Suggested tags:
```
v0.1-phase0  - Phase 0: Project Setup
v0.2-phase1  - Phase 1: Tasks & Todo
v0.3-phase2  - Phase 2: Rich Notes
v0.4-phase3  - Phase 3: Weather
v0.5-phase4  - Phase 4: Settings
v0.6-phase5  - Phase 5: Voice Memos
v0.7-phase6  - Phase 6: Dashboard
v1.0-release - Phase 7: Polish & Complete
```

---

## .gitignore Overview

We exclude:
- bin/, obj/, Debug/, Release/ (build output)
- .vs/, .idea/, .vscode/* (IDE settings)
- *.db, *.db3, *.apk, *.ipa (artifacts)
- NuGet caches

We include:
- Documentation (*.md)
- Source code (*.cs, *.xaml)
- Config (.editorconfig, .gitignore)

---

## GitHub Repository Setup

1) Create repo: https://github.com/new (no README, no .gitignore)  
2) Link local to remote:
```bash
git remote add origin https://github.com/YOUR_USERNAME/personal-hub-maui.git
git branch -M main
git push -u origin main --tags
```

---

## Useful Git Commands

```bash
# Status
git status
# Log
git log --oneline --graph --decorate
# Diff
git diff
# Undo last commit, keep changes
git reset --soft HEAD~1
```

---

## Initial Commit Checklist

- [x] .gitignore configured
- [x] .editorconfig added
- [x] Documentation present
- [x] Phase 0 complete
- [x] Project builds
- [x] No secrets committed

---

Happy building with pure .NET tooling! 🚀

