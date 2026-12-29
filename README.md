# ORVYN Racing

A code-first Unity 6.3 racing game starter. First milestone: a playable procedural circuit, car physics, chase camera, speed HUD, keyboard and Android touch controls.

## Setup
1. Open this folder in Unity Hub with Unity 6000.3.0f1 (include Android Build Support for APK builds).
2. Open **Tools → ORVYN → Create Racing Demo Scene**.
3. Press Play. Controls: WASD / arrows, Space handbrake, R reset. Touch devices show steering and throttle controls.

## CI
GitHub Actions builds Windows x64 and Android APK. Add your Unity activation file as repository secret `UNITY_LICENSE` before running cloud builds. Never commit license files or passwords.

This is a playable foundation, not a finished AAA simulator. Next milestones: improved vehicle dynamics, sound, opponents, menus, track art and progression.
