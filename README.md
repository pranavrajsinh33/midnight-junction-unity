# Midnight Junction 1.3

A single-player Android railway game made in Unity 6000.7.1f1. This build uses an adaptive fullscreen canvas with a 480 × 270 control area and landscape touch controls. No extra plugins are needed.

## Play on a phone

Copy [MidnightJunction.apk](Builds/Android/MidnightJunction.apk) to a 64-bit ARM Android phone running Android 8.0 or newer. Open the file in Files and tap Install. If prompted, allow that file manager to install this APK, then turn the permission back off after installation. This is a locally signed test build for direct installation.

## Tutorial

Choose Tutorial on the title screen. The lesson waits for you to tap the outlined control. Practice with the Express, two freight inspections, Mail and the Ghost. The checklist tracks each test. After the last train leaves, choose Start Shift for a fresh game or Main Menu to repeat the lesson.

## Your first shift

1. Choose Start Shift and read the field guide. Begin Watch starts the five-minute clock.
2. The top telegraph slip is the next train. The arrow shows direction. T1, T2 or T3 is the requested track. The final number counts down in seconds.
3. The first Express wants T1. The gold label shows the current route. Leave the levers alone and tap the T1 label to set its signal green. Wait for the train to enter.
4. For the next freight, tap SW-A to select T2. Tap the T2 label for green. Wait for it to stop in the middle.
5. Tap UV, TAP and TEMP. The first freight has a fake seal. Tap SID to arm the siding and then HOLD. The siding resets after stamping.
6. Later, tap the paper to compare results against the orders. Hold fake or ghost seals, hollow hulls and boilers over the temperature limit. Pass clean trains. Other trains keep coming during inspections.

## Dispatch

SW-A toggles tracks 1 and 2. SW-B overrides it with track 3 until toggled off. Switching routes and changing lights are separate actions. Signals stay set. Each group has red, amber and green lamps from left to right. Red buys up to five seconds. Amber slows entry. Green clears at full speed. Clear the platform before the next train arrives. A question mark resolves seven seconds before entry. Storms can briefly freeze levers.

Three mistakes end the run. Buy upgrades with wages after shifts. Endless mode continues beyond the fifth shift. Upgrades last for one run. Audio settings and the best train count persist. Pause with the top bar or Android Back. M controls music, S controls sound effects and R controls rain. Music can also be toggled on the title screen.

## Open in Unity

In Unity Hub choose Add from disk and select the Midnight Junction folder containing Assets, Packages and ProjectSettings. If using the source ZIP, extract it first. Open Assets/Junction.unity, select Game and press Play. The scene draws its graphics at runtime. Click with the mouse to simulate a tap.

To rebuild, select Android in File > Build Profiles, switch platform if needed, then choose Junction > Build Android APK. The command writes MidnightJunction.apk in the project folder. Install Android Build Support with SDK, NDK and OpenJDK through Unity Hub if moving to another machine.

## Source map

- Assets/Junction.cs controls trains, shifts, hazards, audio and scoring.
- Assets/Desk.cs handles menus, touch regions and inspection tools.
- Assets/Yard.cs draws the layered yard, signals and weather.
- Assets/TrackProjection.cs defines the shared turnout and siding curves, ties, raised rails and station platform.
- Assets/Locomotive.cs projects the sprites into 2.5D, with articulated car bodies, wheel rotation, crank rods and moving headlight beams. Each car spans two bogies. Wheel contact points use the same curve as the track.
- Assets/MovementChecks.cs runs both directions through the turnout and emergency siding via -executeMethod Junction.CheckMovement. Set JUNCTION_FRAMES to an existing directory to capture individual frames.
- Assets/RollingStock/TrainModels.cs defines the four original CC0 train sprites. Their transparent PNG exports live alongside the source. The renderer generates sprites from the C# definitions at runtime. Run the editor checks to regenerate the PNGs after editing those definitions.
- Assets/Training.cs controls the untimed practice level.
- Assets/Resources/Night.ogg is the 47-second looping piano and strings theme generated with Sound. It uses a one-second crossfade.
- Assets/Display.cs extends the booth to the screen edges and maps safe-area touch input.
- Assets/Pixel.cs draws the pixel canvas and bitmap text.
- Assets/Checks.cs contains Unity Editor simulations invoked with -executeMethod Junction.CheckGame. They write sample frames to the parent directory.
- Assets/Editor/RailBuild.cs configures the Android player and build.

The game uses original pixel art, generated sound effects, rain and music. Traffic uses timed approaches and lane occupancy. The upgrade shop contains six choices. Testing covered simulated gameplay in Unity Editor, not physical Android hardware.
