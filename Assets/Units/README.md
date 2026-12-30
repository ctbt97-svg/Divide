# RTS Units Pack

Retro low-poly units for strategy games, free: 86 animated units in eight factions — the Kingdom of Men, the Orc Horde, the Mountain Dwarves, the Undead, the Demons, the Wood Elves, the Lizardfolk and the Heavenly Host. Each unit is one skinned mesh with one painted pixel atlas (128 px; 256 px for cavalry), a plain humanoid skeleton in T-pose bind, team colours as options, and 13 to 18 baked clips: idles, walk, run, attacks, defend, hit and deaths, plus unit-specific moves such as casting, working or rallying.

## What is in here

- `glb/` — web-ready glTF 2.0. Draco geometry, WebP textures. Load these in
  three.js, React Three Fiber, Babylon or anything that reads glTF on the web.
  `catalog.glb` is the whole kit on one grid.
- `dcc/` — the same models without Draco, with PNG/JPEG textures, for Blender,
  Unity, Unreal, Godot and any importer that needs no decoder.
- `components/` — typed React Three Fiber components, one per model.
- `preview/showroom.html` — open it with a double click, no server needed.
- `palettes.json` — the pack's colours as data.
- `manifest.json` — every file with its size and sha256.

## 60-second start

**three.js** — the web files are Draco-compressed, so point a loader at a decoder:

```js
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { DRACOLoader } from 'three/addons/loaders/DRACOLoader.js';

const draco = new DRACOLoader();
draco.setDecoderPath('https://www.gstatic.com/draco/versioned/decoders/1.5.7/');
const loader = new GLTFLoader().setDRACOLoader(draco);
const gltf = await loader.loadAsync('glb/rts-units-footman.glb');
scene.add(gltf.scene);
```

**React Three Fiber** — copy the component you need out of `components/`, put the
matching `.glb` where your bundler can serve it, and render it. The components
expect `three`, `@react-three/fiber` and `@react-three/drei` in your project; the
pack deliberately ships no `package.json`, so nothing here pins your versions.

**Blender** — `File ▸ Import ▸ glTF 2.0` and pick a file from `dcc/`. Everything is
authored in real-world metres with the origin on the ground footprint.

**Unity** — install glTFast (`com.unity.cloud.gltfast`), then drop files from `dcc/`
into Assets. **Unreal Engine 5** — import from `dcc/`; the built-in glTF importer
reads them. **Godot 4** — copy files from `dcc/` into the project; Godot imports
.glb natively. The `dcc/` files need no Draco decoder.

## Characters: skeleton and clips

86 models are one skinned mesh each, bound to its own skeleton (21–53 bones),
and carry their animations as named clips in the same file. Loaded without playing
a clip, a model stands in its bind pose.

Every one of them has `Idle1`, `Idle2`, `Walk`, `Run`, `Attack1`, `DefendIn`, `DefendLoop`, `DefendOut`, `Hit`, `Death1`, `Death2`, `Victory`.
Some also have `Attack2`, `Attack3`, `ShieldBash`, `Work1`, `Work2`, `Carry`, `Volley`, `Reload`, `Brace`, `Cast1`, `Cast2`, `Taunt`, `Command`, `Aim`, `Rally`, `Rear`, `Kick`, `Roar`, `Drum`, `Slam`, `Gore`, `Whirl`, `Repair`, `Butt`, `Bomb`, `Stoke`, `Execute`, `Play`, `Snipe`, `WingHop`, `Gust`; `manifest.json` → `rigs` lists each model's clips with their length in seconds.

```js
import * as THREE from 'three';
import { clone } from 'three/addons/utils/SkeletonUtils.js';

// One loaded file, many units: clone with SkeletonUtils so each copy gets its own bones.
const unit = clone(gltf.scene);
const mixer = new THREE.AnimationMixer(unit);
const walk = mixer.clipAction(THREE.AnimationClip.findByName(gltf.animations, 'Walk'));
walk.play();
// every frame: mixer.update(deltaSeconds);
```

**Blender** imports each clip as an action on the armature (Dope Sheet ▸ Action
Editor, or the NLA). **Unity** (glTFast) imports the clips as legacy or Mecanim
animation clips on the model; **Unreal** imports them as animation sequences of the
skeletal mesh; **Godot** puts them in an `AnimationPlayer`.

**Team colours.** In the editor every unit has team and material colour options; a file
carries the colours it was exported with, painted into its atlas (one texture per unit,
sampled with nearest filtering — keep it that way in your engine, or the pixels blur).
To recolour a team, repaint those texels or swap the texture.

## Scale and orientation

One unit is one metre. +Y is up, and models face -Z. Origins sit on the ground
footprint, so dropping one at y = 0 puts it on the ground.

## Checking the download

`manifest.json` lists a sha256 for every file. On macOS or Linux:

```sh
shasum -a 256 glb/rts-units-footman.glb
```

See LICENSE.txt for what you may do with these files.
