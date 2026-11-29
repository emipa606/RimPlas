using Verse;

namespace RimPlas;

public class CompProperties_SecurityReact : CompProperties
{
    public string SecurityHediff;

    public float SecuritySeverity;
    public float radius;

    public CompProperties_SecurityReact()
    {
        compClass = typeof(CompSecurityReact);
    }
}