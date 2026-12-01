using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace Amnabi;

public sealed class ListColor : IExposable
{
    public List<Color> internalList = [];

    public void ExposeData()
    {
        Scribe_Collections.Look(ref internalList, "internalList", LookMode.Value);
    }
}