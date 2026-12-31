using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using Verse;

namespace TidyTabs;

public sealed class TabDiagnostics : GameComponent
{
    private readonly HashSet<Type> failedTabs = new();
    private Func<Pawn, bool>? isGuest;
    private Pawn? selected;
    private long nextCheck;
    private string? lastReport;
    private bool reportedError;

    public TabDiagnostics(Game game) { }

    public override void FinalizeInit()
    {
        try
        {
            // Hospitality's guest tab is also visible for traders. Use membership instead.
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var utility = assembly.GetType("Hospitality.Utilities.GuestUtility");
                if (utility == null) continue;
                var method = utility.GetMethod("IsGuest", [typeof(Pawn)]);
                if (method == null || !method.IsStatic || method.ReturnType != typeof(bool))
                {
                    Log.Warning("[Tidy Tabs] Hospitality guest lookup is unavailable. Guests will use Outsiders.");
                    break;
                }
                isGuest = method.CreateDelegate<Func<Pawn, bool>>();
                break;
            }
        }
        catch (Exception error)
        {
            Log.Warning($"[Tidy Tabs] Guest lookup unavailable. Using Outsiders. {error}");
        }

        Log.Message($"[Tidy Tabs] 0.0.1 diagnostics active. Hospitality detection: {isGuest != null}.");
    }

    public override void GameComponentUpdate()
    {
        if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null ||
            Find.Selector.SingleSelectedObject is not Pawn pawn || !pawn.RaceProps.Humanlike)
        {
            selected = null;
            lastReport = null;
            return;
        }

        long now = Environment.TickCount64;
        if (selected == pawn && now < nextCheck) return;
        if (selected != pawn) lastReport = null;
        selected = pawn;
        nextCheck = now + 1000;

        try
        {
            var pane = (MainTabWindow_Inspect)MainButtonDefOf.Inspect.TabWindow;
            var tabs = pane.CurTabs;
            if (tabs == null) return;

            var report = new StringBuilder();
            report.Append($"[Tidy Tabs] {pawn.LabelShortCap} ({pawn.ThingID}) | {ProfileFor(pawn)}");
            int total = 0;
            int visible = 0;
            foreach (var tab in tabs)
            {
                if (tab == null) continue;
                total++;
                var type = tab.GetType();
                string status;
                try
                {
                    status = !tab.IsVisible ? "unavailable" : tab.Hidden ? "hidden" : "visible";
                    if (status == "visible") visible++;
                }
                catch (Exception error)
                {
                    status = "visibility error";
                    if (failedTabs.Add(type))
                        Log.Warning($"[Tidy Tabs] Could not inspect {type.FullName}: {error}");
                }

                report.AppendLine();
                report.Append($"  {status} | {tab.labelKey} | {type.FullName} | {type.Assembly.GetName().Name}");
            }

            report.AppendLine();
            report.Append($"  {visible} visible of {total} tabs");
            string snapshot = report.ToString();
            if (snapshot == lastReport) return;
            lastReport = snapshot;
            Log.Message(snapshot);
        }
        catch (Exception error)
        {
            if (reportedError) return;
            reportedError = true;
            Log.Warning($"[Tidy Tabs] Could not read the inspection pane: {error}");
        }
    }

    private string ProfileFor(Pawn pawn)
    {
        if (pawn.IsPrisonerOfColony) return "Prisoners";
        if (pawn.IsSlaveOfColony) return "Slaves";
        if (pawn.IsFreeNonSlaveColonist) return "Colonists";
        try
        {
            if (isGuest?.Invoke(pawn) == true) return "Guests";
        }
        catch (Exception error)
        {
            isGuest = null;
            Log.Warning($"[Tidy Tabs] Hospitality lookup failed. Using Outsiders for this game. {error}");
        }
        return "Outsiders";
    }
}
