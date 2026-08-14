# CarWash Unity 3D - Feature Branch

This branch contains a 3D scaffold for the Car Washing Android game targeting the latest Unity LTS. It includes C# scripts, wiring instructions, and an assets-download helper to bring in small placeholder assets (low-poly car, dirt decal, particle prefab, and a short water-splash SFX).

Contents added in this branch:
- Assets/Scripts/ (C# scripts for gameplay, UI, audio, upgrades)
- README.md (this file)
- .gitignore (Unity defaults)
- Assets/Placeholders/download_assets.sh (helper script with links to recommended free assets)

What I included
- Full C# scripts for GameManager, CarDirt3D (dirt/decal control), WashTool3D (touch/mouse input + particle spawn), UpgradeSystem (ScriptableObject), UIManager, AudioManager, ParticleTrigger.

Placeholders / Assets
I did not commit large binary files to keep the repo small. Instead the branch includes a download script (Assets/Placeholders/download_assets.sh) that will download small, free assets into the project for you to import.

Recommended workflow after pulling this branch:
1) Open Unity Hub and create a new 3D project using the Latest LTS (recommended).
2) Pull or switch to the branch feature/unity-3d-setup in your local repo.
3) Move the Assets/Scripts folder into your Unity project's Assets/ directory (if not already in the project root).
4) Run the helper script to fetch placeholder assets (see below) or manually import your own.

Wiring instructions are in the next section.

Asset download helper (UNIX / macOS / WSL Linux)
- Make the script executable and run it from the repository root:

  chmod +x Assets/Placeholders/download_assets.sh
  ./Assets/Placeholders/download_assets.sh

This will download a small low-poly car model (FBX), a PNG dirt decal, a simple particle prefab .prefab (actually as a unitypackage or instructions), and a short splash WAV into Assets/Placeholders/DownloadedAssets/.

If you prefer manual download, see the 'ASSET SOURCES' section below for links.

ASSET SOURCES (suggested free assets)
- Low-poly car model (free): https://opengameart.org/content/low-poly-car
- Dirt decal / dirt texture: https://opengameart.org/content/rusty-dirt-psd-or-texture-pack
- Water splash SFX (short): https://freesound.org/ (search 'water splash' and use Creative Commons 0 or attribution-free files)
- Particle prefab: Create one in Unity (see README instructions)

Android Build notes
- Switch platform to Android in Build Settings.
- Player Settings: set package name (com.yourcompany.carwash), set minimum API level (API 21+ recommended), set Scripting Backend to IL2CPP or Mono for testing.
- For release builds configure a keystore; for debug testing the default debug keystore is fine.

If you'd like me to also push a small unitypackage containing the placeholder model and audio, I can add it — confirm and I will upload it to the branch.
