# Mechanical Kitbash & Hard-Surface Detail Pack (30 Animated Pieces + SFX)

![Full 30-Piece Pack — Active Frame](Previews/preview_active_f55.png)

A modular collection of animated industrial props for game environments, visualization and motion design. The pack includes a master Blender scene, full-pack FBX and GLB exports, individual models, five mechanical sound effects and a Unity audio trigger.

## Showcase

| Coilover, pressure gauge & gearbox | Meshed 14T steel & 10T brass gears |
| --- | --- |
| ![Helical coilover shock, 3D-tick pressure gauge and finned gearbox](Previews/macro_coilover.png) | ![Meshed involute gears](Previews/macro_gears.png) |
| Aerospace corner gusset | NEMA junction box |
| ![Gusset with machined flange boss and detent pin](Previews/macro_gusset.png) | ![Hollow junction box with PCB, busbars, capacitors and cable glands](Previews/macro_jbox.png) |
| Industrial draw-toggle latch | Rest pose — frame 1 |
| ![Latch with chrome strike pin and padlock eye](Previews/macro_latch.png) | ![Rest pose — frame 1](Previews/preview_rest_f1.png) |

[Additional gusset bolt close-up](Previews/macro_gusset_bolts_verified.png)

## Technical highlights

- 30 modular props across six categories, with 73 consolidated meshes and approximately 103K polygons.
- Baked bevels, unit scale, CAD-style split normals at 42° and no stray empties in the master scene.
- Seamless 120-frame loop at 24 fps (5 seconds), with matching first and last poses.
- Full-pack FBX and GLB exports plus 30 origin-centered individual exports in each format. FBX uses -Z forward and Y up. The full GLB contains the unified `MechKitbashPack_All_Loop` clip.
- 13 procedural PBR materials and a Studio Softbox HDRI setup in the Blender scene, including worn powder coat, cast metal, brushed steel, brass, copper, rubber, PCB, glass and LED materials.
- Five synthesized industrial WAV effects, synced Blender VSE audio and a Unity C# Animation Event helper.

## Included pieces

| Category | Model names |
| --- | --- |
| Pistons | KB_Piston_Compact, KB_Piston_DualRod, KB_Piston_Flanged, KB_Piston_Heavy, KB_Piston_Medium |
| Valves & pipes | KB_Valve_Handwheel, KB_Valve_Lever, KB_Pipe_Elbow90, KB_Pipe_TJunction, KB_PressureGauge |
| Armor plates | KB_Plate_Gusset, KB_Plate_Hatch, KB_Plate_HexVent, KB_Plate_LouverVent, KB_Plate_Ribbed |
| Gears & gearboxes | KB_Gear_Large, KB_Gear_Pinion, KB_Gear_TwinFrame, KB_Gearbox_Housing, KB_ShaftCoupler |
| Hinges & brackets | KB_Hinge_Triple, KB_Bracket_L, KB_Clamp_U, KB_Latch_Heavy, KB_Mount_Swivel |
| Cable connectors & conduits | KB_Conn_Bulkhead, KB_Conn_CablePlug, KB_Conn_CircularSocket, KB_Conn_JunctionBox, KB_Conn_TerminalBlock |

## Files

- `MechKitbashPack_Master.blend` — master scene, materials, lighting, animation and audio timeline.
- `Pack/` — full-pack FBX and GLB.
- `Individual_FBX/` and `Individual_GLB/` — 30 separate models per format, centered at the origin.
- `Audio/` — gearbox whir, hydraulic hiss, valve creak, heavy hatch clank and connector lock WAVs.
- `Scripts/KitbashSoundTrigger.cs` — Unity audio helper.
- `Previews/` — showcase renders.

## Quick start

### Unity

Import the FBX and WAVs into Assets. Select the model in the Inspector and enable animation import. Add `KitbashSoundTrigger` to the animated object with an AudioSource, then assign the five clips. Add Animation Events to the imported clip using the cue sheet below. For a looping gearbox sound, enable **Play Loop On Start** on the helper.

### Godot

Import the GLB into the project and instantiate it in a scene. Select the imported animation in AnimationPlayer and enable looping as needed. Add AudioStreamPlayer3D nodes for the WAVs and call `play()` from animation method tracks at the desired times.

### Unreal Engine

Import the FBX with animations enabled. Use the imported animation in an Animation Sequence or Blueprint. Add sound cues with Animation Notifies at the times below. Assign project materials as needed.

### Blender

Open the master `.blend` to inspect the materials, per-piece NLA loops and studio setup. Scrub frames 1–120 or play the VSE audio timeline. Use the individual exports when only one prop is needed.

### Animation and SFX cues

| Frame | Time | Cue |
| --- | --- | --- |
| 1 | 0.00s | `sfx_gearbox_whir_loop.wav` (loop) |
| 2 | 0.08s | `PlayHydraulicHiss()` |
| 14 | 0.58s | `PlayValveTurn()` |
| 32 | 1.33s | `PlayConnectorLock()` |
| 48 | 2.00s | `PlayHeavyHatchClank()` |
| 72 | 3.00s | `PlayHydraulicHiss()` |
| 82 | 3.42s | `PlayConnectorLock()` |
| 92 | 3.83s | `PlayHeavyHatchClank()` |

Times use the supplied cue sheet convention of frame number divided by 24, with the initial loop starting at 0.00s. Check event placement against your engine's imported clip timing.

## Material note

Procedural PBR node graphs live inside `MechKitbashPack_Master.blend`. The FBX and GLB exports preserve the 13 clean material slots for engine shader and texture assignment. Recreate or bake procedural detail for the target renderer as needed.

## Disclosure and license

Created with AI-assisted procedural Blender (`bpy` / `bmesh`) scripting. Distributed under the [MIT License](LICENSE).
