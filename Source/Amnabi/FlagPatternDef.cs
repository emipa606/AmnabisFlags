using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Amnabi;

public class FlagPatternDef : Def
{
    private readonly List<float> availableRandomizedAngles = [];

    public readonly string category = "None";

    public Vector2 generateScale = new(1f, 1f);

    public readonly float probability = 1f;

    public List<string> tags = [];

    private string texture;

    [Unsaved] private Texture2D theTexture;

    public List<string> themeTags = [];

    public FactionDef usedForFaction;

    public Texture2D Pattern
    {
        get
        {
            if (theTexture != null)
            {
                return field;
            }

            theTexture = ContentFinder<Texture2D>.Get(texture);
            if (theTexture != null)
            {
                field = FlagsCore.CreateTextureFromBase(theTexture);
            }

            return field;
        }
    }

    public bool isNormalPattern()
    {
        return !category.Equals("None");
    }

    public float getRandomAngle()
    {
        return availableRandomizedAngles.NullOrEmpty() ? 0f : availableRandomizedAngles.RandomElement();
    }
}