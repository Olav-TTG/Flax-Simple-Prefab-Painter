#if FLAX_EDITOR
using System;
using System.Collections.Generic;
using FlaxEngine;
using FlaxEditor;
using FlaxEditor.Viewport;
using FlaxEditor.Gizmo;
using FlaxEditor.SceneGraph;

namespace PrefabPainter;

[ExecuteInEditMode]
public class PrefabPainter : Script
{
    [HideInEditor]
    public bool paintToggle;

    [HideInEditor]
    public bool continuousPaint;

    [HideInEditor]
    public bool followSurfaceNormal;

    [Tooltip("Spacing between spawned prefabs when continuously painting")]
    public float prefabSpacing = 50f;

    [EditorDisplay(null, "Prefab List")]
    [Tooltip("List of prefabs and their respective spawn settings")]
    public PrefabPainterData[] prefabPainterData;

    private RandomStream random;
    private MainEditorGizmoViewport viewport;
    private Ray mouseRay;
    private TransformGizmo gizmo;
    private SceneGraphNode node;
    private Vector3 lastPos;
    private bool mouseDownCont = false;
    private bool mouseDown = false;
    private bool mouseUp = false;
    private bool spacingTrigger = false;

    public override void OnLateUpdate()
    {
        //idk, I felt this is a decent seed method
        int seed = (int)(Time.TimeSinceStartup * 100f);
        random = new RandomStream(seed);

        //Actor containing the script to force selection after placing prefab
        node = Editor.Instance.Scene.GetActorNode(Actor);

        //Viewport stuff obviously
        viewport = Editor.Instance.Windows.EditWin.Viewport;
        mouseRay = viewport.MouseRay;
        gizmo = viewport.TransformGizmo;

        //Mouse input stuff
        mouseDownCont = Input.GetMouseButton(MouseButton.Left) && !gizmo.IsControllingMouse;
        mouseDown = Input.GetMouseButtonDown(MouseButton.Left) && !gizmo.IsControllingMouse;
        mouseUp = Input.GetMouseButtonUp(MouseButton.Left);

        RayCastHit hit;

        if(paintToggle && !continuousPaint && mouseUp && prefabPainterData != null && prefabPainterData.Length != 0)
        {
            Physics.RayCast(mouseRay.Position, mouseRay.Direction, out hit);
            if(hit.Collider != null)
            {
                if(!Editor.Instance.SceneEditing.Selection.Contains(node))
                {
                    //Fighting the built-in selection, pop whatever we selected from the undo stack
                    Editor.Instance.Undo.UndoOperationsStack.PopHistory();
                    //Clear selection and add prefab painter back to selection, it's cleaner this way
                    Editor.Instance.SceneEditing.Selection.Clear();
                    Editor.Instance.SceneEditing.Selection.Add(node);
                    Editor.Instance.SceneEditing.OnSelectionChanged();
                }
                //Select and spawn a random prefab from the list
                if(!followSurfaceNormal)
                    SpawnRandomPrefab(prefabPainterData, Actor, hit.Point, Vector3.Up, random);
                if(followSurfaceNormal)
                    SpawnRandomPrefab(prefabPainterData, Actor, hit.Point, hit.Normal, random);
            }
        }

        //Continuous painting mode, initial mouse press
        if((mouseDown || spacingTrigger) && paintToggle && continuousPaint && prefabPainterData != null && prefabPainterData.Length != 0)
        {
            Physics.RayCast(mouseRay.Position, mouseRay.Direction, out hit);
            if(hit.Collider != null)
            {
                //Select and spawn a random prefab from the list
                if(!followSurfaceNormal)
                    SpawnRandomPrefab(prefabPainterData, Actor, hit.Point, Vector3.Up, random);
                if(followSurfaceNormal)
                    SpawnRandomPrefab(prefabPainterData, Actor, hit.Point, hit.Normal, random);

                //Store last position for spacing
                lastPos = hit.Point;
                spacingTrigger = false;
            }
        }
        //Continuous painting mode, continuous mouse press
        if(mouseDownCont && paintToggle && continuousPaint && prefabPainterData != null && prefabPainterData.Length != 0)
        {
            Physics.RayCast(mouseRay.Position, mouseRay.Direction, out hit);
            if(hit.Collider != null && Vector3.Distance(hit.Point, lastPos) >= prefabSpacing)
            {
                spacingTrigger = true;
            }
        }

        if(paintToggle && continuousPaint && mouseUp && Physics.RayCast(mouseRay.Position, mouseRay.Direction))
        {
            if(!Editor.Instance.SceneEditing.Selection.Contains(node))
            {
                //Fighting the built-in selection, pop whatever we selected from the undo stack
                Editor.Instance.Undo.UndoOperationsStack.PopHistory();
                //Clear selection and add prefab painter back to selection, it's cleaner this way
                Editor.Instance.SceneEditing.Selection.Clear();
                Editor.Instance.SceneEditing.Selection.Add(node);
                Editor.Instance.SceneEditing.OnSelectionChanged();
            }
        }
    }

    public static void SpawnRandomPrefab(PrefabPainterData[] prefabPainterData, Actor parent, Vector3 position, Vector3 normal, RandomStream random)
    {
        //Put PrefabPainterData into list to do fancy list stuff
        List<PrefabPainterData> prefabDataList = new List<PrefabPainterData>();

        //Filter away PrefabPainterData without enabled set to true
        foreach(PrefabPainterData data in prefabPainterData)
        {
            //Some null check redundancies
            if(data != null && data.enable && data.prefab != null)
                prefabDataList.Add(data);
        }

        if(prefabDataList.Count > 0)
        {
            //Array containing only PrefabPainterData with enabled set to true
            PrefabPainterData prefabData = prefabDataList[random.RandRange(0, prefabDataList.Count - 1)];
            
            Quaternion alignToNormal = Quaternion.FindBetween(Vector3.Up, normal);

            //Randomized position, with normalized offset
            Vector3 randomPosisiton = new Vector3(
                                                random.RandRange(-prefabData.randomPositionOffset.X, prefabData.randomPositionOffset.X),
                                                random.RandRange(-prefabData.randomPositionOffset.Y, prefabData.randomPositionOffset.Y),
                                                random.RandRange(-prefabData.randomPositionOffset.Z, prefabData.randomPositionOffset.Z)
                                                );
            Vector3 randomPosisitonNormalized = new Vector3(
                                                random.RandRange(-prefabData.randomPositionOffset.X, prefabData.randomPositionOffset.X),
                                                random.RandRange(-prefabData.randomPositionOffset.Y, prefabData.randomPositionOffset.Y),
                                                random.RandRange(-prefabData.randomPositionOffset.Z, prefabData.randomPositionOffset.Z)
                                                ).Normalized;

            //Rotate positions to align with normal
            Vector3 alignedPosition = Vector3.Transform(prefabData.positionOffset + (randomPosisitonNormalized * randomPosisiton), alignToNormal);

            position += alignedPosition;

            //Randomizing rotation
            Vector3 rotationOffset = new Vector3(
                                        random.RandRange(prefabData.randomRotationMin.X, prefabData.randomRotationMax.X),
                                        random.RandRange(prefabData.randomRotationMin.Y, prefabData.randomRotationMax.Y),
                                        random.RandRange(prefabData.randomRotationMin.Z, prefabData.randomRotationMax.Z)
                                        );
            
            Quaternion localRotation = Quaternion.Euler(rotationOffset);
            Quaternion quaternion = alignToNormal * localRotation;
            
            //Randomizing scale
            float randomScale = random.RandRange(prefabData.randomScaleMin, prefabData.randomScaleMax);
            Vector3 scale = new Vector3(
                                randomScale,
                                randomScale,
                                randomScale
                                );
            
            //Spawn the selected prefab
            SpawnPrefab(
                        prefab: prefabData.prefab,
                        parent: parent,
                        transform: new Transform(position, quaternion, scale)
                        );
        }
    }

    public static Actor SpawnPrefab(Prefab prefab, Actor parent, Transform transform)
    {
        //Put prefab into instance
        Actor instance = PrefabManager.SpawnPrefab(
                                                    prefab: prefab,
                                                    parent: null,
                                                    transform: transform
                                                    );

        //Use this spawner instead since it records undo
        Editor.Instance.SceneEditing.Spawn(
                                            actor: instance,
                                            parent,
                                            autoSelect: false
                                            );

        return instance;
    }
}
#endif