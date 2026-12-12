using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using advancementchart.Model;
using advancementchart.Model.Ranks;
using OfficeOpenXml;

namespace advancementchart.Reports
{
    /// <summary>
    /// The troop advancement poster: an Excel workbook with a row per scout (by patrol) and a column per requirement, one sheet up to First Class and one from Star on, plus a merit badge key.
    /// </summary>
    public class TroopReport : IReport
    {
        /// <summary>
        /// Creates the report for the given scouts.
        /// </summary>
        public TroopReport(List<TroopMember> scouts)
        {
            Scouts = scouts;
        }

        /// <summary>
        /// The scouts shown on the chart.
        /// </summary>
        public List<TroopMember> Scouts { get; set; }

        /// <summary>
        /// The Eagle-required merit badge columns, in sheet order. A column with several names is a
        /// group of mutually exclusive badges (e.g. Emergency Preparedness or Lifesaving) that
        /// share one column.
        /// </summary>
        internal static readonly string[][] EagleBadgeColumns =
        {
            new[] { MeritBadge.FirstAid },
            new[] { MeritBadge.CitizenshipCommunity },
            new[] { MeritBadge.CitizenshipNation },
            new[] { MeritBadge.CitizenshipSociety },
            new[] { MeritBadge.CitizenshipWorld },
            new[] { MeritBadge.Communication },
            new[] { MeritBadge.Cooking },
            new[] { MeritBadge.PersonalFitness },
            new[] { MeritBadge.EmergencyPreparedness, MeritBadge.Lifesaving },
            new[] { MeritBadge.EnvironmentalScience, MeritBadge.Sustainability },
            new[] { MeritBadge.PersonalManagement },
            new[] { MeritBadge.Swimming, MeritBadge.Hiking, MeritBadge.Cycling },
            new[] { MeritBadge.Camping },
            new[] { MeritBadge.FamilyLife },
        };

        /// <summary>
        /// The <see cref="EagleBadgeColumns"/> for badges that are Eagle-required according to
        /// <paramref name="eagleRequired"/>. The Eagle merit badge requirement has exactly one named
        /// column per required badge (Citizenship in Society drops out when its window closes), so
        /// writing more or fewer would misalign every column after it.
        /// </summary>
        internal static List<string[]> EagleColumnsFor(IReadOnlySet<string> eagleRequired)
        {
            return EagleBadgeColumns.Where(column => column.Any(eagleRequired.Contains)).ToList();
        }

        /// <summary>Writes a bold, bottom-aligned header label rotated 90 degrees.</summary>
        private static void WriteRotatedHeader(ExcelWorksheet wks, CellAddress cell, string text)
        {
            wks.Cells[cell].Value = text;
            wks.Cells[cell].Style.TextRotation = 90;
            wks.Cells[cell].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            wks.Cells[cell].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Bottom;
            wks.Cells[cell].Style.Font.Bold = true;
        }

        /// <summary>
        /// Writes the column headings for a rank's requirements starting after <paramref name="cell"/>.
        /// </summary>
        /// <param name="wks">The worksheet to write to.</param>
        /// <param name="cell">The cell before the rank's first column.</param>
        /// <param name="rank">The rank whose requirements head the columns.</param>
        /// <param name="title">Overrides the rank's name as the merged header text (used for "Bronze Palm #2").</param>
        /// <returns>The address of the rank's last (the "Earned") column.</returns>
        protected CellAddress AddHeader(ExcelWorksheet wks, CellAddress cell, Rank rank, string title = null)
        {
            CellAddress rangeStart = new CellAddress(cell);
            rangeStart.ColumnNumber++;
            rangeStart.Row--;
            rangeStart.Row--;
            foreach (var req in rank.Requirements)
            {
                cell.ColumnNumber++;
                if (req is EagleMeritBadgeRequirement)
                {
                    var mbReq = req as EagleMeritBadgeRequirement;

                    CellAddress desc = new CellAddress(cell);
                    desc.Row--;

                    foreach (var column in EagleColumnsFor(MeritBadge.GetEagleRequired()))
                    {
                        WriteRotatedHeader(wks, desc, string.Join(" / ", column));
                        desc.ColumnNumber++;
                    }

                    for (int i = 0; i < mbReq.Elective; i++)
                    {
                        WriteRotatedHeader(wks, desc, "Elective Merit Badge");
                        desc.ColumnNumber++;
                    }

                    CellAddress mbStart = new CellAddress(cell);
                    CellAddress mbEnd = new CellAddress(mbStart);
                    mbEnd.ColumnNumber += mbReq.Total - 1;
                    using (ExcelRange r = wks.Cells[$"{mbStart}:{mbEnd}"])
                    {
                        r.Merge = true;
                        r.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        r.Style.Font.Bold = true;
                        r.Value = req.Name;
                    }
                    cell.ColumnNumber = mbEnd.ColumnNumber;
                }
                else if (req is MeritBadgeRequirement)
                {
                    var mbReq = req as MeritBadgeRequirement;

                    CellAddress desc = new CellAddress(cell);
                    desc.Row--;
                    for (int i = 0; i < mbReq.Required; i++)
                    {
                        WriteRotatedHeader(wks, desc, "Eagle Required Merit Badge");
                        desc.ColumnNumber++;
                    }
                    for (int i = 0; i < mbReq.Elective; i++)
                    {
                        WriteRotatedHeader(wks, desc, "Elective Merit Badge");
                        desc.ColumnNumber++;
                    }

                    CellAddress mbStart = new CellAddress(cell);
                    CellAddress mbEnd = new CellAddress(mbStart);
                    mbEnd.ColumnNumber += mbReq.Total - 1;
                    using (ExcelRange r = wks.Cells[$"{mbStart}:{mbEnd}"])
                    {
                        r.Merge = true;
                        r.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        r.Style.Font.Bold = true;
                        r.Value = req.Name;
                    }
                    cell.ColumnNumber = mbEnd.ColumnNumber;
                }
                else
                {
                    CellAddress desc = new CellAddress(cell);
                    desc.Row--;
                    WriteRotatedHeader(wks, desc, req.Description);

                    wks.Cells[cell].Value = req.Name;
                    wks.Cells[cell].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    wks.Cells[cell].Style.Font.Bold = true;
                }
            }
            cell.ColumnNumber++;
            wks.Cells[cell].Value = "Earned";
            wks.Cells[cell].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
            wks.Cells[cell].Style.Font.Bold = true;
            CellAddress rangeEnd = new CellAddress(cell);
            rangeEnd.Row--;
            rangeEnd.Row--;
            using (ExcelRange r = wks.Cells[$"{rangeStart}:{rangeEnd}"])
            {
                r.Merge = true;
                r.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                r.Style.Font.Bold = true;
                r.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                r.Style.Fill.BackgroundColor.SetColor(rank.FillColor);
                r.Value = title ?? rank.Name;
            }

            return cell;
        }

        /// <summary>
        /// Writes the badge's BSA id into the cell, with the badge name as a cell comment.
        /// </summary>
        private static void SetBadgeCell(ExcelWorksheet wks, CellAddress cell, MeritBadge badge)
        {
            var c = wks.Cells[cell];
            c.Value = badge.BsaId;
            c.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            var comment = c.AddComment(badge.Name, "Advancement Chart");
            comment.AutoFit = true;
        }

        /// <summary>
        /// The Scout Advancement palm column (0-based, cycling Bronze, Gold, Silver) for each of the scout's palms, in order.
        /// Each palm goes in the next column of its own type so a header such as "Gold Palm #2" never holds another type's data.
        /// </summary>
        private static IEnumerable<int> PalmColumnIndexes(TroopMember scout)
        {
            int next = 0;
            foreach (var palm in scout.EaglePalms)
            {
                int column = Math.Max(palm.Pin > 0 ? palm.Pin - 1 : 0, next);
                while (column % 3 + 1 != (int)palm.Type) { column++; }
                yield return column;
                next = column + 1;
            }
        }

        /// <summary>
        /// Writes one scout's progress on a rank's requirements starting after <paramref name="cell"/>.
        /// </summary>
        /// <returns>The address of the rank's last (the "Earned") column.</returns>
        protected CellAddress AddContent(ExcelWorksheet wks, CellAddress cell, Rank rank)
        {
            foreach (var req in rank.Requirements)
            {
                if (req is EagleMeritBadgeRequirement)
                {
                    var mbReq = req as EagleMeritBadgeRequirement;
                    // Extra badges from an either-or group (e.g. Lifesaving after Emergency
                    // Preparedness) are already in the elective list.
                    var (required, elective) = mbReq.SplitEarned();

                    foreach (var column in EagleColumnsFor(MeritBadge.GetEagleRequired()))
                    {
                        cell.ColumnNumber++;
                        var selected = required.Where(mb => column.Contains(mb.Name)).ToList();
                        if (selected.Count > 0)
                        {
                            SetBadgeCell(wks, cell, selected[0]);
                        }
                    }

                    for (int i = 0; i < mbReq.Elective; i++)
                    {
                        cell.ColumnNumber++;
                        if (i < elective.Count())
                        {
                            SetBadgeCell(wks, cell, elective[i]);
                        }
                    }
                }
                else if (req is MeritBadgeRequirement)
                {
                    var mbReq = req as MeritBadgeRequirement;
                    var required = mbReq.MeritBadges.Where(mb => mb.Earned && mb.EagleRequired).OrderBy(mb => mb.DateEarned).ThenBy(mb => mb.BsaId).ToList();
                    var elective = mbReq.MeritBadges.Where(mb => mb.Earned && !mb.EagleRequired).OrderBy(mb => mb.DateEarned).ThenBy(mb => mb.BsaId).ToList();
                    for (int i = 0; i < mbReq.Required; i++)
                    {
                        cell.ColumnNumber++;
                        if (i < required.Count())
                        {
                            SetBadgeCell(wks, cell, required[i]);
                        }
                    }
                    for (int i = 0; i < mbReq.Elective; i++)
                    {
                        cell.ColumnNumber++;
                        if (i < elective.Count())
                        {
                            SetBadgeCell(wks, cell, elective[i]);
                        }
                    }
                }
                else
                {
                    cell.ColumnNumber++;
                    wks.Cells[cell].Value = req.Earned ? "●" : "";
                    wks.Cells[cell].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }
            }
            cell.ColumnNumber++;
            if (rank.Earned)
            {
                wks.Cells[cell].Value = rank.DateEarned.Value.ToString("M/yy");
                wks.Cells[cell].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
            }
            return cell;
        }

        /// <summary>
        /// Writes the workbook to <paramref name="outputFilename"/>, replacing any existing file.
        /// </summary>
        public virtual void Run(string outputFilename)
        {
            Console.WriteLine("Running Troop Report");

            if (File.Exists(outputFilename))
                File.Delete(outputFilename);
            var fi = new FileInfo(outputFilename);
            using (var package = new ExcelPackage(fi))
            {
                CellAddress taCell = new CellAddress("A1");
                var ta = package.Workbook.Worksheets.Add("Troop Advancement");
                ta.Cells[taCell].Value = "Troop Advancement Chart";

                List<Tuple<int, int>> taLines = new List<Tuple<int, int>>();
                List<Tuple<int, int>> saLines = new List<Tuple<int, int>>();

                taCell.Row++;
                taCell.Row++;
                int start = taCell.ColumnNumber;
                taCell = AddHeader(ta, taCell, new Scout());
                int end = taCell.ColumnNumber;
                taLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                taCell = AddHeader(ta, taCell, new Tenderfoot());
                end = taCell.ColumnNumber;
                taLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                taCell = AddHeader(ta, taCell, new SecondClass());
                end = taCell.ColumnNumber;
                taLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                taCell = AddHeader(ta, taCell, new FirstClass());
                end = taCell.ColumnNumber;
                taLines.Add(new Tuple<int, int>(start + 1, end));

                CellAddress saCell = new CellAddress("A1");
                var sa = package.Workbook.Worksheets.Add("Scout Advancement");
                sa.Cells[saCell].Value = "Scout Advancement Chart";

                saCell.Row++;
                saCell.Row++;
                start = saCell.ColumnNumber;
                saCell = AddHeader(sa, saCell, new Star());
                end = saCell.ColumnNumber;
                saLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                saCell = AddHeader(sa, saCell, new Life());
                end = saCell.ColumnNumber;
                saLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                saCell = AddHeader(sa, saCell, new Eagle());
                end = saCell.ColumnNumber;
                saLines.Add(new Tuple<int, int>(start + 1, end));
                start = end;
                // Three palm columns always; more are added only if a scout shown here has started or earned them.
                // Merit badge allocation can start palms the export has no rows for, so allocate first.
                var advancementScouts = Scouts
                    .Where(s => !string.Equals(s.Patrol, "Inactive", StringComparison.OrdinalIgnoreCase) && s.FirstClass.Earned)
                    .ToList();
                advancementScouts.ForEach(s => s.AllocateMeritBadges());
                int palmColumns = Math.Max(3, advancementScouts
                    .Select(s => PalmColumnIndexes(s).DefaultIfEmpty(-1).Max() + 1)
                    .DefaultIfEmpty(0)
                    .Max());
                for (int i = 0; i < palmColumns; i++)
                {
                    var palmType = (Palm.PalmType)(i % 3 + 1);
                    saCell = AddHeader(sa, saCell, new Palm(palmType), $"{palmType} Palm #{i / 3 + 1}");
                    end = saCell.ColumnNumber;
                    saLines.Add(new Tuple<int, int>(start + 1, end));
                    start = end;
                }

                var mb = package.Workbook.Worksheets.Add("Merit Badges");

                bool taFrozen = false;
                bool saFrozen = false;

                int taHeaderRow = taCell.Row;
                int saHeaderRow = saCell.Row;

                int taLastRow = taHeaderRow;
                int saLastRow = saHeaderRow;

                string patrol = string.Empty;

                foreach (var patrolScouts in Scouts.Where(s => !string.Equals(s.Patrol, "Inactive", StringComparison.OrdinalIgnoreCase)).GroupBy(s => s.Patrol, s => s, (p, s) => s).OrderBy(s => s.Min(a => a.Scout.DateEarned.HasValue ? a.Scout.DateEarned : DateTime.Now)))
                {
                    foreach (var scout in patrolScouts.OrderBy(s => s.Scout.DateEarned.HasValue ? s.Scout.DateEarned : DateTime.Now).ThenBy(s => s.LastName).ThenBy(s => s.FirstName))
                    {
                        taCell.Row++;
                        taCell.ColumnNumber = 1;

                        if (!taFrozen)
                        {
                            ta.View.FreezePanes(taCell.Row, taCell.ColumnNumber + 1);
                            taFrozen = true;
                        }

                        if (((taCell.Row - taHeaderRow) % 2) > 0)
                        {
                            ta.Row(taCell.Row).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ta.Row(taCell.Row).Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        }

                        if (patrol != scout.Patrol && !string.IsNullOrWhiteSpace(scout.Patrol))
                        {
                            ta.Cells[taCell].Value = scout.Patrol;
                            ta.Cells[taCell].Style.Font.Bold = true;
                            patrol = scout.Patrol;
                            taCell.Row++;
                            taCell.ColumnNumber = 1;
                            if (((taCell.Row - taHeaderRow) % 2) > 0)
                            {
                                ta.Row(taCell.Row).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                ta.Row(taCell.Row).Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            }
                        }

                        taLastRow = taCell.Row;

                        scout.AllocateMeritBadges();

                        ta.Cells[taCell].Value = $"   {scout.DisplayName}";

                        taCell = AddContent(ta, taCell, scout.Scout);
                        taCell = AddContent(ta, taCell, scout.Tenderfoot);
                        taCell = AddContent(ta, taCell, scout.SecondClass);
                        taCell = AddContent(ta, taCell, scout.FirstClass);

                        if (scout.FirstClass.Earned)
                        {
                            saCell.Row++;
                            saCell.ColumnNumber = 1;
                            sa.Cells[saCell].Value = scout.DisplayName;

                            saLastRow = saCell.Row;

                            if (((saCell.Row - saHeaderRow) % 2) > 0)
                            {
                                sa.Row(saCell.Row).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                sa.Row(saCell.Row).Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            }

                            if (!saFrozen)
                            {
                                sa.View.FreezePanes(saCell.Row, saCell.ColumnNumber + 1);
                                saFrozen = true;
                            }

                            saCell = AddContent(sa, saCell, scout.Star);
                            saCell = AddContent(sa, saCell, scout.Life);
                            saCell = AddContent(sa, saCell, scout.Eagle);
                            var palmColumnOf = PalmColumnIndexes(scout).Zip(scout.EaglePalms, (col, p) => (col, p)).ToDictionary(x => x.col, x => x.p);
                            int lastPalmColumn = palmColumnOf.Keys.DefaultIfEmpty(-1).Max();
                            for (int i = 0; i <= lastPalmColumn; i++)
                            {
                                // A palm missing from the cycle (e.g. earned before Scoutbook) leaves its columns blank.
                                saCell = AddContent(sa, saCell, palmColumnOf.TryGetValue(i, out var existing) ? existing : new Palm((Palm.PalmType)(i % 3 + 1)));
                            }
                        }
                    }
                }

                CellAddress cell = new CellAddress("A1");
                bool resize = true;
                foreach (var pair in MeritBadge.BsaMeritBadgeIds)
                {
                    if (cell.Row > 10)
                    {
                        mb.Cells[$"{cell.Column}1:{CellAddress.ColumnIndexToName(cell.ColumnNumber + 1)}10"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick);
                        cell.ColumnNumber += 2;
                        cell.Row = 1;
                        resize = true;
                    }
                    mb.Cells[cell].Value = pair.Value;
                    if (resize) { mb.Column(cell.ColumnNumber).Width = 3.43; }
                    cell.ColumnNumber++;
                    mb.Cells[cell].Value = $"{pair.Key}{(MeritBadge.GetEagleRequired().Contains(pair.Key) ? "*" : "")}";
                    if (resize) { mb.Column(cell.ColumnNumber).Width = 23.93; }
                    resize = false;
                    cell.ColumnNumber--;
                    cell.Row++;
                }
                mb.Cells[$"{cell.Column}1:{CellAddress.ColumnIndexToName(cell.ColumnNumber + 1)}10"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick);

                ta.DefaultColWidth = 0.1;
                ta.Calculate();
                ta.Cells[ta.Dimension.Address].AutoFitColumns(10);
                ta.Cells[ta.Dimension.Address].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick, Color.Black);
                foreach (var tuple in taLines)
                {
                    CellAddress a = new CellAddress(tuple.Item1, 1);
                    CellAddress b = new CellAddress(tuple.Item2, taLastRow);
                    ta.Cells[$"{a}:{b}"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    ta.Cells[$"{a}:{b}"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    ta.Cells[$"{a}:{b}"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    ta.Cells[$"{a}:{b}"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    ta.Cells[$"{a}:{b}"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick, Color.Black);
                }
                ta.Row(taHeaderRow).Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thick;

                sa.DefaultColWidth = 0.1;
                sa.Calculate();
                sa.Cells[sa.Dimension.Address].AutoFitColumns(10);
                sa.Cells[sa.Dimension.Address].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick, Color.Black);
                foreach (var tuple in saLines)
                {
                    CellAddress a = new CellAddress(tuple.Item1, 1);
                    CellAddress b = new CellAddress(tuple.Item2, saLastRow);
                    sa.Cells[$"{a}:{b}"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    sa.Cells[$"{a}:{b}"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    sa.Cells[$"{a}:{b}"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    sa.Cells[$"{a}:{b}"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    sa.Cells[$"{a}:{b}"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thick, Color.Black);
                }
                sa.Row(saHeaderRow).Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thick;

                package.Save();
            }
        }
    }
}
