using System.Linq;
using Verse;

namespace RimPlas;

internal static class RPHediffEffecter
{
    internal static void HediffEffect(HediffDef hediffdef, float SeverityToApply, Pawn pawn, BodyPartRecord part)
    {
        if (pawn.RaceProps.IsMechanoid || hediffdef == null)
        {
            return;
        }

        if (ImmuneTo(pawn, hediffdef))
        {
            return;
        }

        if (pawn.health.WouldDieAfterAddingHediff(hediffdef, part, SeverityToApply))
        {
            return;
        }

        var health = pawn.health;
        Hediff hediff;
        if (health == null)
        {
            hediff = null;
        }
        else
        {
            var hediffSet = health.hediffSet;
            hediff = hediffSet?.GetFirstHediffOfDef(hediffdef);
        }

        var hashediff = hediff;
        if (hashediff != null)
        {
            hashediff.Severity += SeverityToApply;
            return;
        }

        var addhediff = HediffMaker.MakeHediff(hediffdef, pawn, part);
        addhediff.Severity = SeverityToApply;
        pawn.health.AddHediff(addhediff, part);
    }

    private static bool ImmuneTo(Pawn pawn, HediffDef def)
    {
        var hediffs = pawn.health.hediffSet.hediffs;
        foreach (var curStage in hediffs.Select(h => h.CurStage))
        {
            if (curStage?.makeImmuneTo == null)
            {
                continue;
            }

            if (curStage.makeImmuneTo.Any(hediffDef => hediffDef == def))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool HasHediff(Pawn pawn, HediffDef def)
    {
        var health = pawn.health;
        var HS = health?.hediffSet;
        return HS?.GetFirstHediffOfDef(def) != null;
    }
}