Below is a self-contained dev instruction document to paste to the next agent.

---

# Unity Android Tablet Air Combat Game — Technical Development Plan

## 1. Project Goal

Build a **Unity 6 LTS air-combat game prototype** for **Android tablets, Android 12+**, with:

```text
- Semi-realistic Rigidbody flight physics
- Touch controls
- Multiple cameras
- Machine guns
- Missiles later
- Air enemies
- Water/ship enemies
- Ocean arena
- Sounds
- Explosions
- Mobile performance from day one
```

This is **not** a full flight simulator. It should feel physically believable: thrust pushes the aircraft forward, inertia matters, drag slows the plane, lift depends on speed and orientation, and controls become weak at low speed.

Target: **stable 30 FPS on mid-range Android tablets**, then optimize toward 60 FPS.

Unity supports Android well below Android 12, and current Unity Android docs list Vulkan and OpenGL ES 3.x support, so targeting Android 12/API 31+ is safe. ([Unity Documentation][1])

---

# 2. Engine and Platform Stack

Use:

```text
Engine: Unity 6 LTS
Language: C#
Renderer: Universal Render Pipeline / URP
Platform: Android tablets
Minimum Android: Android 12 / API 31
Architecture: ARM64 only
Scripting backend: IL2CPP
Input: Unity Input System
Camera: Cinemachine
Audio: Unity built-in AudioSource/AudioMixer
VFX: Built-in Particle System first
Physics: Unity Rigidbody physics
UI: uGUI first; UI Toolkit later if desired
```

Use **URP**, not HDRP. URP is Unity’s cross-platform optimized render pipeline for targets from mobile to higher-end hardware. ([Unity Documentation][2])

Use the **Unity Input System**, not the legacy input system. Unity describes it as the newer, more flexible, better-supported input path. ([Unity Documentation][3])

---

# 3. Android Build Settings

Set these early:

```text
File > Build Profiles:
- Platform: Android

Player Settings:
- Minimum API Level: Android 12 / API 31
- Target API Level: Highest Installed
- Scripting Backend: IL2CPP
- Target Architectures: ARM64 only
- Internet Access: Auto
- Write Permission: Internal
- Managed Stripping Level: Medium
- Texture Compression: ASTC
- Install Location: Prefer External or Automatic
```

Graphics:

```text
Graphics API:
- Prefer Vulkan first
- Keep OpenGLES3 fallback if device compatibility is needed
```

Android Vulkan support is broadly available on modern Android devices; Android’s own docs state Vulkan is available from Android 7/API 24 and all 64-bit Android 10+ devices support Vulkan 1.1. ([Android Developers][4])

Quality:

```text
Target FPS:
- First target: 30 FPS
- Later target: 60 FPS

Application.targetFrameRate = 30 initially.
Disable VSync on mobile.
```

---

# 4. Repository / Unity Project Structure

Create:

```text
Assets/
  _Game/
    Scenes/
      MainMenu.unity
      OceanArena_Prototype.unity
      Test_AircraftPhysics.unity
      Test_Weapons.unity
      Test_AI.unity

    Scripts/
      Core/
        GameBootstrap.cs
        GameConstants.cs
        LayerMasks.cs
        Team.cs
        ObjectPool.cs
        Poolable.cs
        SimpleTimer.cs

      Aircraft/
        AircraftInputSource.cs
        TouchFlightInput.cs
        GamepadFlightInput.cs
        AircraftPhysics.cs
        AircraftMotorDebug.cs
        AircraftWeapons.cs
        AircraftAudio.cs
        AircraftEffects.cs
        AircraftConfig.cs

      Camera/
        CameraSwitcher.cs
        CameraMode.cs
        CameraShake.cs
        MissileCameraTarget.cs

      Weapons/
        WeaponConfig.cs
        WeaponController.cs
        GunWeapon.cs
        MissileLauncher.cs
        Projectile.cs
        HomingMissile.cs
        ExplosionDamage.cs
        ImpactEffectSpawner.cs

      Damage/
        Health.cs
        Damageable.cs
        DamageInfo.cs
        Hitbox.cs
        TeamDamageFilter.cs

      AI/
        EnemyBrain.cs
        EnemyState.cs
        TargetSensor.cs
        AirEnemyController.cs
        ShipEnemyController.cs
        TurretController.cs
        AimSolver.cs
        SpawnManager.cs

      Audio/
        AudioManager.cs
        AudioEvent.cs
        EngineAudioController.cs

      UI/
        HUDController.cs
        MobileHUDController.cs
        VirtualJoystick.cs
        MobileThrottleControl.cs
        MobileFireButton.cs
        DamageIndicator.cs
        PauseMenu.cs

      World/
        OceanScroller.cs
        FloatingOrigin.cs
        BoundsLimiter.cs
        MissionManager.cs

      Performance/
        QualityScaler.cs
        RuntimeStatsOverlay.cs

    Prefabs/
      Aircraft/
        PlayerAircraft.prefab
        EnemyDrone.prefab

      Weapons/
        BulletProjectile.prefab
        Missile.prefab
        Explosion.prefab

      Enemies/
        EnemyShip.prefab
        AntiAirTurret.prefab

      VFX/
        GunMuzzleFlash.prefab
        BulletImpact.prefab
        WaterImpact.prefab
        ExplosionSmall.prefab
        SmokeTrail.prefab

      UI/
        MobileHUD.prefab

    ScriptableObjects/
      AircraftConfigs/
        PlayerAircraftConfig.asset
        EnemyDroneConfig.asset

      WeaponConfigs/
        MachineGunConfig.asset
        MissileConfig.asset

      EnemyConfigs/
        DroneAIConfig.asset
        ShipTurretConfig.asset

    Materials/
    Models/
    Textures/
    Audio/
```

---

# 5. Scene Architecture

## Main scene: `OceanArena_Prototype`

Must include:

```text
- Directional Light
- Simple skybox
- Fog enabled
- Large ocean plane
- Player spawn point
- Enemy spawn points
- Ship spawn points
- MissionManager
- SpawnManager
- MobileHUD
- Main Camera with Cinemachine Brain
- Cinemachine cameras
```

Do not create a huge world yet. Start with a bounded combat arena:

```text
Arena radius: 3000–6000 meters
Flight ceiling: 1200–2500 meters
Minimum altitude warning: 20 meters
Ocean height: y = 0
```

---

# 6. Rendering and Mobile Visual Rules

Use:

```text
URP Mobile profile
Simple Lit shaders where possible
Baked or mixed lighting
One main directional light
Low real-time shadow distance
Low cascade count
Low particle overdraw
Low-poly aircraft and ships
Compressed textures
LOD Groups
```

Avoid:

```text
HDRP
Volumetric clouds
Screen-space reflections
Real-time ocean simulation
Huge terrain
High-poly cockpit
Too many transparent particles
Multiple real-time shadowed lights
Realtime GI
```

Ocean implementation:

```text
Use a large plane mesh.
Use scrolling normal maps.
Use simple color gradient/fresnel if cheap.
Use fake water hit particles.
Do not simulate waves physically.
```

---

# 7. Core Gameplay Architecture

Use component-based prefabs.

## Player aircraft prefab

`PlayerAircraft.prefab`:

```text
GameObject: PlayerAircraft
  Rigidbody
  Collider
  AircraftPhysics
  TouchFlightInput
  AircraftWeapons
  AircraftAudio
  AircraftEffects
  Health
  Damageable
  Camera target child objects:
    ChaseCameraTarget
    CockpitCameraTarget
    LookAtTarget
  Weapon mount child objects:
    GunLeft
    GunRight
    MissileMountLeft
    MissileMountRight
```

Rigidbody settings:

```text
Mass: 1500
Use Gravity: true
Linear Damping: 0
Angular Damping: 1.5
Interpolation: Interpolate
Collision Detection: Continuous Dynamic
```

---

# 8. Flight Physics Requirements

The aircraft must move through force-based physics, not direct transform movement.

Core model:

```text
Throttle applies thrust along transform.forward.
Velocity is produced by Rigidbody forces.
Drag opposes velocity.
Side-slip drag resists sideways sliding.
Lift depends on speed and angle of attack.
Pitch/yaw/roll apply relative torque.
Control authority scales with airspeed.
Gravity is enabled.
```

Initial `AircraftPhysics.cs`:

```csharp
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AircraftPhysics : MonoBehaviour
{
    [Header("References")]
    public Rigidbody rb;

    [Header("Inputs")]
    [Range(0f, 1f)] public float throttle;
    [Range(-1f, 1f)] public float pitch;
    [Range(-1f, 1f)] public float yaw;
    [Range(-1f, 1f)] public float roll;

    [Header("Flight")]
    public float maxThrust = 30000f;
    public float dragCoefficient = 0.04f;
    public float liftCoefficient = 1.2f;
    public float pitchPower = 9000f;
    public float yawPower = 2500f;
    public float rollPower = 13000f;
    public float minControlSpeed = 20f;
    public float fullControlSpeed = 120f;

    [Header("Stability")]
    public float angularDamping = 1.5f;
    public float sideSlipDrag = 2.5f;
    public float forwardDragMultiplier = 1.0f;
    public float verticalDragMultiplier = 0.5f;

    [Header("Debug")]
    public float speed;
    public Vector3 localVelocity;
    public float angleOfAttack;
    public float controlAuthority;

    void Reset()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody>();

        rb.useGravity = true;
        rb.mass = 1500f;
        rb.linearDamping = 0f;
        rb.angularDamping = angularDamping;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        speed = velocity.magnitude;
        localVelocity = transform.InverseTransformDirection(velocity);

        ApplyThrust();
        ApplyAerodynamicDrag();
        ApplyLift();
        ApplyControls();
    }

    void ApplyThrust()
    {
        rb.AddForce(transform.forward * (throttle * maxThrust), ForceMode.Force);
    }

    void ApplyAerodynamicDrag()
    {
        if (speed > 0.1f)
        {
            Vector3 drag = -rb.linearVelocity.normalized * speed * speed * dragCoefficient;
            rb.AddForce(drag, ForceMode.Force);
        }

        Vector3 sideSlip = transform.right * localVelocity.x;
        rb.AddForce(-sideSlip * sideSlipDrag, ForceMode.Force);

        Vector3 verticalSlip = transform.up * localVelocity.y;
        rb.AddForce(-verticalSlip * verticalDragMultiplier, ForceMode.Force);
    }

    void ApplyLift()
    {
        if (speed < 1f) return;

        angleOfAttack = Mathf.Atan2(-localVelocity.y, Mathf.Abs(localVelocity.z));
        float aoaClamped = Mathf.Clamp(angleOfAttack, -0.6f, 0.6f);

        float liftAmount = speed * speed * liftCoefficient * aoaClamped;

        rb.AddForce(transform.up * liftAmount, ForceMode.Force);
    }

    void ApplyControls()
    {
        controlAuthority = Mathf.InverseLerp(minControlSpeed, fullControlSpeed, speed);

        Vector3 torque = new Vector3(
            pitch * pitchPower,
            yaw * yawPower,
            -roll * rollPower
        ) * controlAuthority;

        rb.AddRelativeTorque(torque, ForceMode.Force);
    }

    public float GetSpeedKph()
    {
        return speed * 3.6f;
    }
}
```

Long-term improvements:

```text
- Stall behavior
- Flap/airbrake support
- Boost/afterburner
- Altitude-dependent air density
- Damage affecting control surfaces
- Separate wing lift points
- Better missile evasion dynamics
```

Do not implement those until the MVP works.

---

# 9. Touch Input Architecture

The game must be playable on Android tablets without keyboard.

Controls:

```text
Left virtual joystick:
- X = roll
- Y = pitch

Right vertical slider:
- throttle

Yaw:
- left/right yaw buttons
or
- right joystick horizontal axis

Buttons:
- Fire gun
- Fire missile
- Switch camera
- Pause
```

Create input abstraction:

```csharp
public interface IAircraftInputSource
{
    float Pitch { get; }
    float Roll { get; }
    float Yaw { get; }
    float Throttle { get; }
    bool FirePrimaryHeld { get; }
    bool FireSecondaryPressed { get; }
    bool SwitchCameraPressed { get; }
}
```

Then `TouchFlightInput` writes values into `AircraftPhysics` and `AircraftWeapons`.

Do not bind gameplay directly to UI buttons inside flight physics. Keep input separate.

---

# 10. Camera System

Use Cinemachine.

Create:

```text
CM_ChaseCamera
CM_CockpitCamera
CM_CinematicSideCamera
CM_MissileCamera later
```

Main camera:

```text
Main Camera
  CinemachineBrain
```

Switch cameras by priority:

```text
Chase priority = 20
Cockpit priority = 10
Inactive cameras = 0
```

`CameraSwitcher.cs` should cycle modes:

```text
Chase
Cockpit
Cinematic
MissileFollow later
```

Camera requirements:

```text
- Chase camera follows smoothly
- Chase camera should not roll too aggressively with aircraft
- Cockpit camera can roll with aircraft
- Add camera shake on explosions/damage
- Add FOV increase with speed later
```

---

# 11. Weapon System

Start with machine gun.

## Weapon architecture

```text
AircraftWeapons
  owns multiple WeaponController components

WeaponController
  abstract base

GunWeapon
  fire rate
  damage
  projectile speed
  spread
  muzzle points
  object pool

MissileLauncher later
  lock-on
  cooldown
  missile pool
```

## Projectile design

Use pooled projectiles.

Do not instantiate/destroy bullets during combat.

`Projectile`:

```text
Fields:
- speed
- damage
- lifetime
- team
- owner
- impact effect
- Rigidbody optional

Behavior:
- OnSpawn: set velocity/direction
- Move forward
- Raycast between previous and current position to avoid tunneling
- On hit: apply damage, spawn impact, return to pool
- On lifetime expired: return to pool
```

For mobile, prefer simple non-Rigidbody bullet movement with raycast sweep.

Missiles later:

```text
- Rigidbody or transform-based movement
- max turn rate
- acceleration
- target lock
- proximity fuse
- smoke trail
```

---

# 12. Damage System

Create:

```csharp
public enum Team
{
    Neutral,
    Player,
    Enemy
}
```

`DamageInfo`:

```csharp
public struct DamageInfo
{
    public float Amount;
    public Team SourceTeam;
    public GameObject Source;
    public Vector3 Point;
    public Vector3 Direction;
}
```

`Health`:

```text
- maxHealth
- currentHealth
- OnDamaged event
- OnDeath event
- invulnerable flag for debugging
```

`Damageable`:

```text
- receives DamageInfo
- forwards to Health
- ignores friendly fire if configured
```

Explosion:

```text
Physics.OverlapSphere
For every Damageable:
- distance falloff
- line of sight optional later
- apply damage
```

---

# 13. Enemy AI

Do not use NavMesh for flying enemies.

Use custom steering.

## Air enemy states

```text
Idle
Patrol
Chase
Attack
Evade
Dead
```

Air behavior:

```text
- Detect player inside radius
- Turn toward predicted target position
- Maintain preferred attack distance
- Fire if angle to target is below threshold
- Evade if too close
- Break off after attack pass
```

Air enemy steering:

```text
desiredDirection = predicted target position - current position
localDesired = transform.InverseTransformDirection(desiredDirection)

pitch = -localDesired.y
yaw = localDesired.x
roll = -localDesired.x
throttle = based on distance/speed
```

Simplify first. Make it fun before making it smart.

## Ship enemy

Ship behavior:

```text
- Stays at ocean height
- May be static first
- Has turret child object
- Turret rotates yaw toward player
- Gun barrel pitches toward player
- Fires anti-air projectile if player in range/cone
```

Turret requirements:

```text
- yaw rotation limited or unlimited
- pitch min/max
- fire cooldown
- lead target approximately
```

Implement simple aim prediction:

```text
predictedPosition = targetPosition + targetVelocity * timeToTarget
timeToTarget = distance / projectileSpeed
```

---

# 14. Object Pooling

Required for:

```text
- Bullets
- Missiles
- Explosions
- Muzzle flashes
- Smoke trails
- Water impacts
- Enemy spawns later
```

Create generic `ObjectPool`.

Every poolable object implements:

```csharp
public interface IPoolable
{
    void OnSpawned();
    void OnDespawned();
}
```

Never use `Destroy()` during active combat except for scene teardown.

---

# 15. Audio

Use built-in Unity audio first.

Audio categories:

```text
- Engine loop
- Wind loop
- Gun fire
- Missile launch
- Missile lock
- Explosion
- Bullet impact
- Water impact
- Warning beep
- UI click
```

Use `AudioMixer` groups:

```text
Master
SFX
Engine
Weapons
UI
Music
```

Aircraft audio:

```text
engine pitch = lerp by throttle and speed
engine volume = throttle
wind volume = speed
warning beep = lock/damage state
```

Mobile rule:

```text
Limit simultaneous explosion/gun sounds.
Use audio source pooling.
Avoid too many 3D AudioSources.
```

---

# 16. HUD / Mobile UI

HUD must show:

```text
- Speed
- Altitude
- Health
- Throttle
- Crosshair
- Enemy target marker
- Fire button
- Missile button
- Camera switch button
- Pause button
```

For first prototype use uGUI Canvas.

Canvas settings:

```text
Canvas Scaler:
- UI Scale Mode: Scale With Screen Size
- Reference Resolution: 1920 x 1200 or 1920 x 1080
- Match: 0.5
```

Tablet layout:

```text
Left lower area: joystick
Right lower area: fire/missile buttons
Right side vertical: throttle slider
Top left: health/speed/altitude
Top right: pause/camera
Center: crosshair
```

---

# 17. Layers and Collision Matrix

Create layers:

```text
Player
EnemyAir
EnemyWater
ProjectilePlayer
ProjectileEnemy
Terrain
Water
Trigger
Pickup
```

Collision rules:

```text
ProjectilePlayer hits EnemyAir, EnemyWater, Terrain, Water
ProjectilePlayer ignores Player, ProjectilePlayer, Trigger

ProjectileEnemy hits Player, Terrain, Water
ProjectileEnemy ignores EnemyAir, EnemyWater, ProjectileEnemy, Trigger

Player hits Terrain, Water, EnemyAir, EnemyWater
EnemyAir hits Terrain, Water, Player
```

Use `Physics.IgnoreLayerCollision` or Project Settings > Physics matrix.

---

# 18. Performance Budget

Initial mobile target:

```text
Resolution scale: 0.75–1.0
FPS: 30 stable
Visible enemies: 5–10 max initially
Active projectiles: 100 max
Active missiles: 10 max
Particle systems: capped
Real-time lights: 1 directional only
Shadow distance: low
Texture max size: 1024 or 2048
```

Optimization rules:

```text
- Use object pooling
- Use LODs
- Use baked lighting
- Use GPU instancing where useful
- Compress textures with ASTC
- Reduce transparent particle overdraw
- Avoid Update loops on hundreds of objects
- Cache references
- Avoid LINQ in gameplay loops
- Avoid allocations in Update/FixedUpdate
- Profile on real Android tablet early
```

Add `RuntimeStatsOverlay`:

```text
- FPS
- Frame time
- Active enemies
- Active projectiles
- Active particles
```

---

# 19. Development Milestones

## Milestone 0 — Project setup

Deliver:

```text
- Unity 6 project
- URP enabled
- Android build profile
- Input System installed
- Cinemachine installed
- OceanArena_Prototype scene
- Empty mobile build successfully runs on Android tablet
```

Acceptance:

```text
APK installs and opens on Android 12+ tablet.
Scene renders at 30 FPS with ocean plane and sky.
```

---

## Milestone 1 — Aircraft flight

Deliver:

```text
- Player aircraft prefab
- Rigidbody semi-realistic flight
- Touch joystick pitch/roll
- Throttle slider
- Yaw buttons
- Speed/altitude display
```

Acceptance:

```text
Aircraft accelerates only through thrust.
Aircraft keeps inertia.
Drag slows it down.
Lift allows climbing at speed.
Controls weaken at low speed.
Can fly around ocean arena on tablet.
```

---

## Milestone 2 — Cameras

Deliver:

```text
- Chase camera
- Cockpit camera
- Camera switch button
- Stable mobile camera behavior
```

Acceptance:

```text
Player can switch cameras.
Chase camera is readable and comfortable.
Cockpit camera works without nausea-level shake.
```

---

## Milestone 3 — Weapons and damage

Deliver:

```text
- Machine gun
- Projectile pool
- Muzzle flash
- Bullet impact
- Health/Damageable system
- Simple target dummy
```

Acceptance:

```text
Holding fire shoots pooled bullets.
Bullets damage and destroy target dummy.
No GC spikes from firing.
```

---

## Milestone 4 — Air enemy

Deliver:

```text
- Enemy drone prefab
- AirEnemyController
- Pursuit behavior
- Enemy health/death
- Explosion VFX/SFX
```

Acceptance:

```text
Enemy drone detects and chases player.
Enemy can be destroyed.
MissionManager tracks enemy death.
```

---

## Milestone 5 — Water enemy

Deliver:

```text
- Enemy ship prefab
- TurretController
- Anti-air projectile
- Ship health/death
```

Acceptance:

```text
Ship turret tracks player.
Ship fires at player.
Player can destroy ship.
```

---

## Milestone 6 — First playable mission

Deliver:

```text
- Spawn 3 drones
- Spawn 2 ships
- Player health
- Mission complete condition
- Restart button
- Pause menu
- Basic audio mix
```

Acceptance:

```text
Game is playable on Android tablet.
Mission starts, combat happens, enemies die, mission completes.
Restart works.
30 FPS stable on target device.
```

---

# 20. Long-Term Architecture

After MVP, expand in this order:

## Phase 2 — Better combat

```text
- Homing missiles
- Lock-on UI
- Missile warning
- Flares/chaff
- Enemy attack passes
- Better target prediction
- Damage zones
```

## Phase 3 — Better flight

```text
- Stall warning
- Stall behavior
- Airbrake
- Boost/afterburner
- Altitude air density
- Separate wing lift points
- Control surface damage
```

## Phase 4 — Missions

```text
- Wave spawning
- Escort mission
- Defend carrier
- Destroy convoy
- Boss ship
- Timed objectives
```

## Phase 5 — Progression

```text
- Aircraft upgrades
- Weapon loadouts
- Unlockable planes
- Score/rank system
```

## Phase 6 — Visual polish

```text
- Better ocean shader
- Better explosions
- Contrails
- Missile smoke
- Screen shake
- Camera FOV by speed
- Damage smoke trails
```

Only after all this consider:

```text
- Multiplayer
- Large open world
- Advanced weather
- Realistic cockpit
- Carrier landing
```

---

# 21. Hard Constraints

Do not do these in MVP:

```text
- No multiplayer
- No HDRP
- No realistic ocean simulation
- No full flight simulator aerodynamics
- No DOTS/ECS
- No giant terrain
- No high-poly cockpit
- No paid framework dependency
- No asset-heavy architecture
- No PC-first control assumptions
```

The project must be **Android-first** from day one.

Every system must be tested on an Android tablet early, not only in the Unity Editor.

[1]: https://docs.unity3d.com/6000.2/Documentation/Manual/android-requirements-and-compatibility.html?utm_source=chatgpt.com "Android requirements and compatibility"
[2]: https://docs.unity3d.com/6000.4/Documentation/Manual/urp/urp-introduction.html?utm_source=chatgpt.com "Introduction to the Universal Render Pipeline"
[3]: https://docs.unity3d.com/Manual/Input.html?utm_source=chatgpt.com "Manual: Input"
[4]: https://developer.android.com/games/develop/vulkan/overview?utm_source=chatgpt.com "Use Vulkan for graphics | Android game development"
