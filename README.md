# Simple Prefab Painter
A simple brush-less prefab painter for Flax Engine, useful for quickly painting prefabs across your scenes.
Meant for use in editor and not meant for runtime.

## Setup

1. Download repo.
2. Copy files to your projects source folder.
3. Thats it.
It's not a plugin after all so files need to be copied manually.

## Usage

1. Add 'PrefabPainter.cs' to an Actor.
2. Open the 'Prefab List', click the plus sign or by manually typing the size of the list, add prefabs to the elements.
3. Click the green **Start Painting** button to begin painting.
   - The button should turn red and show **Painting** while paiting.
4. Click anywhere in the Editor viewport to paint the prefabs from the list onto geometry.
   - Only geometry with collisions are painted on.
5. Click the now red button showing **Painting** to stop painting.

## Optional Controls

- **Continuous Paint**: Enables click-and-drag painting. Very janky, would not suggest using this mode.
- **Follow Slope**: Spawned prefabs align to the surface normal they are painted on.
- **Prefab Spacing**: Spacing of prefabs when **Continuous Paint** mode is on. Otherwise does nothing.

## Prefab Settings

- **Enable**: A toggle per prefab which dictates whether or not to include the prefab when painting.
- **Prefab**: The reference to the prefab itself.
- **Position Offset**: An offset in X, Y and Z directions of prefab when spawned.
- **Spawn Scale Min** and **Spawn Scale Max**: Minimum and Maximum uniform scaling prefab when spawned.
- **Spawn Rotation Min** and **Spawn Rotation Max**: Minimum and Maximum rotation along X, Y and Z axis of prefab when spawned. Works in conjunction with the **Follow Slope** toggle.

## Notes

- Painting is done without a brush or 'size', and will place prefabs where you click in the viewport.
- Painting will pick randomly from the list of prefabs without weights.
- Painted prefabs will be spawned as a child of the Actor containing the painter script.
- **Continuous Paint** mode might not undo spawned prefabs as smoothly as regular paint mode, along with the box-select showing up when click-and-dragging in the Editor viewport.
- **Follow Slope** with **Position Offset** has not been implemented, the prefab will be offset in world space at the moment.
- Because it's fighting the selection of the editor itself, you will see the gizmo flash breefly of the thing you click on to paint prefabs.