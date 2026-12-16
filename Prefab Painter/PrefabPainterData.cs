#if FLAX_EDITOR
using System;
using System.Collections.Generic;
using FlaxEngine;

namespace PrefabPainter;

public class PrefabPainterData
{
    [Tooltip("Include in random spawning")]
    public bool enable = true;

    [Tooltip("Specified prefab to include in random spawning")]
    public Prefab prefab;

    [Tooltip("Positional offset from spawned center")]
    public Vector3 positionOffset = new Vector3(0f, 0f, 0f);

    [Tooltip("Minimum scale after spawning")]
    public float spawnScaleMin = 1f;

    [Tooltip("Maximum scale after spawning")]
    public float spawnScaleMax = 1f;

    [Tooltip("Minimum rotation after spawning")]
    public Vector3 spawnRotationMin = new Vector3(0f, 0f, 0f);

    [Tooltip("Maximum rotation after spawning")]
    public Vector3 spawnRotationMax = new Vector3(0f, 360f, 0f);
}
#endif