# GameJam ITB

Project Unity untuk GameJam ITB.

## Struktur
```
Assets/
  _Project/          # semua aset milik tim (dipisah dari aset pihak ketiga)
    Art/             # Sprites, Textures, Materials, Models, Animations, Shaders, VFX
    Audio/           # Music, SFX, Mixers
    Fonts/
    Prefabs/         # Characters, Environment, UI
    Scenes/          # Main, Levels, Test
    Scripts/         # Core, Player, Enemies, UI, Managers, Utilities, Data, Editor
    ScriptableObjects/
    Settings/        # URP asset, input actions, dll.
    UI/
  Plugins/
  ThirdParty/        # aset dari Asset Store / luar
Docs/                # GDD, catatan
Builds/              # output build (tidak di-commit)
```

## Setup
1. Buka Unity Hub → **Add project from disk** → pilih folder ini (Unity akan membuat `ProjectSettings/`, `Packages/`, `Library/`).
2. Editor → Project Settings → Version Control: **Visible Meta Files**, Asset Serialization: **Force Text**.
3. `git init` lalu `git lfs install` (aset besar dilacak lewat LFS, lihat `.gitattributes`).

## Konvensi
- Nama script: PascalCase (`PlayerController.cs`), satu class per file.
- Namespace: `GameJamITB.<Folder>`.
- Scene test pribadi taruh di `Scenes/Test/` agar tidak bentrok saat merge.
