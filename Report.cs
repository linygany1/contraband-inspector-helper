using System.Collections.Generic;

namespace InspectorHelper
{
    /// <summary>What the correct inspection report is, taken from the game's own validation code.</summary>
    internal sealed class Report
    {
        public readonly Dictionary<PaperMistakeEntry.Type, bool> Papers = new();
        public readonly Dictionary<FaultyPart.Type, int> Parts = new();
        public bool RestrictionBroken;
        public string MissingDocument;

        static readonly PaperMistakeEntry.Type[] PaperTypes =
        {
            PaperMistakeEntry.Type.NameSurname, PaperMistakeEntry.Type.Stamp, PaperMistakeEntry.Type.PaperColor,
            PaperMistakeEntry.Type.Photo, PaperMistakeEntry.Type.ExpirationDate, PaperMistakeEntry.Type.PassportNumber,
            PaperMistakeEntry.Type.VehicleID, PaperMistakeEntry.Type.VehicleType, PaperMistakeEntry.Type.Cargo,
            PaperMistakeEntry.Type.VehicleWeight
        };

        public static VisualInspectionReport Ui => Refs.dutyFolder == null ? null : Refs.dutyFolder.visualInspectionReport;

        /// <summary>Null when the vehicle has no driver documents to check yet.</summary>
        public static Report Build(Vehicle2 veh)
        {
            var ui = Ui;
            if (ui == null || !ui.initialised) return null;
            var owner = veh.GetAIOwner();
            if (owner == null || owner.documents == null) return null;
            // Until the papers are linked to the vehicle the game's own weight check throws.
            if (owner.documents.vcData == null || Refs.dutyFolderData == null) return null;

            var r = new Report { MissingDocument = owner.documents.missingDocument };
            var data = ui.GenerateReport();
            var table = data.GetMismatchTable(veh);
            foreach (var t in PaperTypes)
                if (table.ContainsKey(t)) r.Papers[t] = table[t];

            // The game answers "is the current mark right?"; ask it about an unmarked box.
            data.dailyRestrictions = false;
            r.RestrictionBroken = !data.CheckDailyRestrictions(veh);

            var parts = veh.io.faultyParts;
            var mine = veh.io.faultyPartsDestroyedByPlayer;
            for (var t = FaultyPart.Type.Window; t <= FaultyPart.Type.Light; t++)
            {
                if (parts == null || !parts.ContainsKey(t)) continue;
                if (mine != null && mine.ContainsKey(t)) continue; // the game ignores these too
                int n = parts[t];
                if (n > 0) r.Parts[t] = n;
            }
            return r;
        }

        /// <summary>Marks the report through the same handlers the buttons use. Returns number of changes.</summary>
        public int Apply()
        {
            var ui = Ui;
            int changes = 0;
            var papers = ui.GetPaperEntries();
            for (int i = 0; i < papers.Count; i++)
            {
                var e = papers[i];
                if (e == null || !Papers.TryGetValue(e.type, out bool want) || e.isMarked == want) continue;
                e.OnPress(); changes++;
            }
            var daily = ui.GetDailyRestricions();
            if (daily != null && daily.isMarked != RestrictionBroken) { daily.OnPress(); changes++; }

            var parts = ui.GetEntries();
            for (int i = 0; i < parts.Count; i++)
            {
                var e = parts[i];
                if (e == null || e.locked) continue;
                Parts.TryGetValue(e.type, out int want);
                if (want > 9) want = 9;
                for (int guard = 0; e.count != want && guard < 10; guard++)
                {
                    if (e.count < want) e.OnIncrease(); else e.OnDecrease();
                    changes++;
                }
            }
            return changes;
        }
    }
}
