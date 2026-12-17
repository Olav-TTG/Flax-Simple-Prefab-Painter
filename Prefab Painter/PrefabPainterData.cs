#if FLAX_EDITOR
using FlaxEngine;

namespace PrefabPainter;

public class PrefabPainterData
{
    [Tooltip("Include in random spawning")]
    public bool enable = true;

    [Tooltip("Specified prefab to include in random spawning")]
    public Prefab prefab;

    [Tooltip("Absolute Positional offset when spawning")]
    public Vector3 positionOffset = new Vector3(0f, 0f, 0f);

    [Tooltip("Random positional offset when spawning")]
    public Vector3 randomPositionOffset = new Vector3(0f, 0f, 0f);

    [Tooltip("Minimum random scale when spawning")]
    public float randomScaleMin = 1f;

    [Tooltip("Maximum random scale when spawning")]
    public float randomScaleMax = 1f;

    [Tooltip("Minimum random rotation when spawning")]
    public Vector3 randomRotationMin = new Vector3(0f, 0f, 0f);

    [Tooltip("Maximum random rotation when spawning")]
    public Vector3 randomRotationMax = new Vector3(0f, 360f, 0f);
}
#endif