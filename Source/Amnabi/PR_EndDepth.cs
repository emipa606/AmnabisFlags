using UnityEngine;

namespace Amnabi;

public sealed class PR_EndDepth : PatternRecursive
{
    public new double getProbability(FactionFlagTags fft, PatternLayer layerNow, int depth)
    {
        return Mathf.Pow(3.5f, depth);
    }
}