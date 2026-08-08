import { useEffect, useMemo, useRef, useState } from "react";
import {
  getResourceSchedules,
  getResourceSchedulingLov,
  updateScheduleDates,
  type ResourceScheduleRow,
} from "../api/resourceSchedulingApi";

type DragEdge = "start" | "end";
type PeriodMode = "day" | "week" | "month";
type RangeMonths = 1 | 2 | 3 | 6;

interface DragState {
  toolSchedId: number;
  edge: DragEdge;
  startX: number;
  originalStartMs: number;
  originalEndMs: number;
}

interface Period {
  startMs: number;
  endMs: number;
  label: string;
  isWeekend?: boolean;
}

interface DayLetter {
  startMs: number;
  label: string;
  isWeekend: boolean;
}

const dayMs = 24 * 60 * 60 * 1000;
const dayWidthPx = 26;

function toDateValue(dateIso: string | null): Date | null {
  if (!dateIso) {
    return null;
  }

  // Date-only strings (e.g. "2024-07-26") are parsed by `Date` as UTC midnight,
  // which shifts a day back once rendered in any timezone behind UTC. Parse
  // these as local calendar dates instead so displayed dates match the source.
  const dateOnlyMatch = /^(\d{4})-(\d{2})-(\d{2})$/.exec(dateIso);
  if (dateOnlyMatch) {
    const [, year, month, day] = dateOnlyMatch;
    return new Date(Number(year), Number(month) - 1, Number(day));
  }

  const date = new Date(dateIso);
  return Number.isNaN(date.getTime()) ? null : date;
}

function formatDate(dateIso: string | null): string {
  const date = toDateValue(dateIso);
  if (!date) {
    return "";
  }

  return date.toLocaleDateString("en-US", {
    year: "numeric",
    month: "short",
    day: "2-digit",
  });
}

function toIsoWithoutTime(ms: number): string {
  const d = new Date(ms);
  const y = d.getFullYear();
  const m = `${d.getMonth() + 1}`.padStart(2, "0");
  const day = `${d.getDate()}`.padStart(2, "0");
  return `${y}-${m}-${day}`;
}

function startOfDay(ms: number): number {
  const d = new Date(ms);
  return new Date(d.getFullYear(), d.getMonth(), d.getDate()).getTime();
}

function startOfWeek(ms: number): number {
  const d = new Date(ms);
  const day = d.getDay();
  const diffToMonday = (day === 0 ? -6 : 1) - day;
  return new Date(d.getFullYear(), d.getMonth(), d.getDate() + diffToMonday).getTime();
}

function startOfMonth(ms: number): number {
  const d = new Date(ms);
  return new Date(d.getFullYear(), d.getMonth(), 1).getTime();
}

function addMonths(ms: number, count: number): number {
  const d = new Date(ms);
  return new Date(d.getFullYear(), d.getMonth() + count, d.getDate()).getTime();
}

function buildPeriods(minMs: number, maxMs: number, mode: PeriodMode): Period[] {
  const periods: Period[] = [];

  if (mode === "day") {
    let cursor = startOfDay(minMs);
    while (cursor < maxMs) {
      const next = cursor + dayMs;
      const dow = new Date(cursor).getDay();
      const label = new Date(cursor).toLocaleDateString("en-US", { weekday: "short", day: "2-digit" });
      periods.push({ startMs: cursor, endMs: next, label, isWeekend: dow === 0 || dow === 6 });
      cursor = next;
    }
  } else if (mode === "week") {
    let cursor = startOfWeek(minMs);
    while (cursor < maxMs) {
      const next = cursor + 7 * dayMs;
      const label = new Date(cursor).toLocaleDateString("en-US", { month: "short", day: "2-digit" });
      periods.push({ startMs: cursor, endMs: next, label: `Wk of ${label}` });
      cursor = next;
    }
  } else {
    let cursor = startOfMonth(minMs);
    while (cursor < maxMs) {
      const next = addMonths(cursor, 1);
      const label = new Date(cursor).toLocaleDateString("en-US", { month: "short", year: "numeric" });
      periods.push({ startMs: cursor, endMs: next, label });
      cursor = next;
    }
  }

  return periods;
}

function buildWeekendBands(minMs: number, maxMs: number): Period[] {
  return buildPeriods(minMs, maxMs, "day").filter((period) => period.isWeekend);
}

function buildMonthHeadings(minMs: number, maxMs: number): Period[] {
  const headings: Period[] = [];
  let cursor = startOfMonth(minMs);
  while (cursor < maxMs) {
    const next = addMonths(cursor, 1);
    const label = new Date(cursor).toLocaleDateString("en-US", { month: "long", year: "numeric" });
    headings.push({ startMs: cursor, endMs: next, label });
    cursor = next;
  }
  return headings;
}

function buildDayLetters(minMs: number, maxMs: number): DayLetter[] {
  const letters: DayLetter[] = [];
  let cursor = startOfDay(minMs);
  while (cursor < maxMs) {
    const dow = new Date(cursor).getDay();
    const label = new Date(cursor).toLocaleDateString("en-US", { weekday: "narrow" });
    letters.push({ startMs: cursor, label, isWeekend: dow === 0 || dow === 6 });
    cursor += dayMs;
  }
  return letters;
}

function tooltipText(row: ResourceScheduleRow): string {
  return [
    `Row       : ${row.rowIdentifier ?? ""}`,
    `Start Date: ${formatDate(row.startDate)}`,
    `End Date  : ${formatDate(row.endDate)}`,
    `Resource  : ${row.resourceName ?? ""}`,
    `UOM       : ${row.uom ?? ""}`,
    `Equipment Set : ${row.equipmentSet ?? ""}`,
    `Demand Days   : ${row.daysRequired ?? ""}`,
    `Days Available: ${row.daysAvailable ?? ""}`,
    `Duration      : ${row.duration ?? ""}`,
    `Demand Qty    : ${row.demandQuantity ?? ""}`,
    `Supply Qty    : ${row.supplyQuantity ?? ""}`,
    `Unmet Demand  : ${row.unmentDemand ?? ""}`,
  ].join("\n");
}

export default function ResourceScheduling() {
  const [region, setRegion] = useState("");
  const [departmentClass, setDepartmentClass] = useState("");
  const [resource, setResource] = useState("");
  const [org, setOrg] = useState("");
  const [equipmentSet, setEquipmentSet] = useState("");

  const [regionsLov, setRegionsLov] = useState<string[]>([]);
  const [departmentClassesLov, setDepartmentClassesLov] = useState<string[]>([]);
  const [resourcesLov, setResourcesLov] = useState<string[]>([]);
  const [orgsLov, setOrgsLov] = useState<string[]>([]);
  const [equipmentSetsLov, setEquipmentSetsLov] = useState<string[]>([]);

  const [rows, setRows] = useState<ResourceScheduleRow[]>([]);
  const [draftById, setDraftById] = useState<Record<number, { startMs: number; endMs: number }>>({});
  const draftByIdRef = useRef<Record<number, { startMs: number; endMs: number }>>({});
  const [dragState, setDragState] = useState<DragState | null>(null);
  const [savingId, setSavingId] = useState<number | null>(null);

  const [loadingLovs, setLoadingLovs] = useState(false);
  const [loadingRows, setLoadingRows] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [periodMode, setPeriodMode] = useState<PeriodMode>("week");
  const [rangeMonths, setRangeMonths] = useState<RangeMonths>(1);

  useEffect(() => {
    document.title = "ADS - Resource Schedule Page";

    async function loadLovs() {
      setLoadingLovs(true);
      setError(null);
      try {
        const [regions, departmentClasses, resources, orgs, equipmentSets] = await Promise.all([
          getResourceSchedulingLov("regions"),
          getResourceSchedulingLov("department-classes"),
          getResourceSchedulingLov("resources"),
          getResourceSchedulingLov("orgs"),
          getResourceSchedulingLov("equipment-sets"),
        ]);

        setRegionsLov(regions);
        setDepartmentClassesLov(departmentClasses);
        setResourcesLov(resources);
        setOrgsLov(orgs);
        setEquipmentSetsLov(equipmentSets);
      } catch {
        setError("Unable to load list values for Resource Schedule Page.");
      } finally {
        setLoadingLovs(false);
      }
    }

    void loadLovs();
  }, []);

  const chartBounds = useMemo(() => {
    let minMs = Number.POSITIVE_INFINITY;
    let maxMs = Number.NEGATIVE_INFINITY;

    rows.forEach((row) => {
      const draft = draftById[row.toolSchedId];
      const startMs = draft?.startMs ?? toDateValue(row.startDate)?.getTime();
      const endMs = draft?.endMs ?? toDateValue(row.endDate)?.getTime();

      if (startMs != null && endMs != null) {
        minMs = Math.min(minMs, startMs);
        maxMs = Math.max(maxMs, endMs);
      }
    });

    if (!Number.isFinite(minMs) || !Number.isFinite(maxMs)) {
      const now = new Date();
      const fallback = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime();
      return { minMs: fallback, maxMs: addMonths(fallback, rangeMonths) };
    }

    const paddedMin = minMs - dayMs;
    const paddedMax = maxMs + dayMs;

    // Period Range only ever extends the visible window (up to 6 months); it
    // never truncates a longer, data-driven span.
    return {
      minMs: paddedMin,
      maxMs: Math.max(paddedMax, addMonths(paddedMin, rangeMonths)),
    };
  }, [rows, draftById, rangeMonths]);

  const totalWidth = ((chartBounds.maxMs - chartBounds.minMs) / dayMs) * dayWidthPx;

  const periods = useMemo(
    () => buildPeriods(chartBounds.minMs, chartBounds.maxMs, periodMode),
    [chartBounds, periodMode],
  );

  const weekendBands = useMemo(
    () => buildWeekendBands(chartBounds.minMs, chartBounds.maxMs),
    [chartBounds],
  );

  const monthHeadings = useMemo(
    () => buildMonthHeadings(chartBounds.minMs, chartBounds.maxMs),
    [chartBounds],
  );

  const dayLetters = useMemo(
    () => buildDayLetters(chartBounds.minMs, chartBounds.maxMs),
    [chartBounds],
  );

  useEffect(() => {
    draftByIdRef.current = draftById;
  }, [draftById]);

  useEffect(() => {
    if (!dragState) {
      return;
    }

    const activeDrag = dragState;

    function onMouseMove(event: MouseEvent) {
      const deltaPx = event.clientX - activeDrag.startX;
      const deltaDays = Math.round(deltaPx / dayWidthPx);
      const deltaMs = deltaDays * dayMs;

      setDraftById((prev) => {
        const next = { ...prev };
        const current = next[activeDrag.toolSchedId] ?? {
          startMs: activeDrag.originalStartMs,
          endMs: activeDrag.originalEndMs,
        };

        if (activeDrag.edge === "start") {
          const startMs = Math.min(activeDrag.originalStartMs + deltaMs, current.endMs);
          next[activeDrag.toolSchedId] = { ...current, startMs };
        } else {
          const endMs = Math.max(activeDrag.originalEndMs + deltaMs, current.startMs);
          next[activeDrag.toolSchedId] = { ...current, endMs };
        }

        return next;
      });
    }

    async function onMouseUp() {
      const draft = draftByIdRef.current[activeDrag.toolSchedId];
      setDragState(null);

      if (!draft) {
        return;
      }

      const startChanged = draft.startMs !== activeDrag.originalStartMs;
      const endChanged = draft.endMs !== activeDrag.originalEndMs;

      if (!startChanged && !endChanged) {
        setDraftById((prev) => {
          const next = { ...prev };
          delete next[activeDrag.toolSchedId];
          return next;
        });
        return;
      }

      setSavingId(activeDrag.toolSchedId);
      setError(null);

      try {
        await updateScheduleDates(
          activeDrag.toolSchedId,
          toIsoWithoutTime(draft.startMs),
          toIsoWithoutTime(draft.endMs),
        );

        setRows((prev) =>
          prev.map((row) => {
            if (row.toolSchedId !== activeDrag.toolSchedId) {
              return row;
            }

            return {
              ...row,
              startDate: toIsoWithoutTime(draft.startMs),
              endDate: toIsoWithoutTime(draft.endMs),
            };
          }),
        );
      } catch {
        setError("Unable to save adjusted schedule dates.");
      } finally {
        setSavingId(null);
        setDraftById((prev) => {
          const next = { ...prev };
          delete next[activeDrag.toolSchedId];
          return next;
        });
      }
    }

    window.addEventListener("mousemove", onMouseMove);
    window.addEventListener("mouseup", () => {
      void onMouseUp();
    }, { once: true });

    return () => {
      window.removeEventListener("mousemove", onMouseMove);
    };
  }, [dragState]);

  async function loadAvailability() {
    setLoadingRows(true);
    setError(null);
    try {
      const data = await getResourceSchedules({
        region,
        departmentClass,
        resource,
        org,
        equipmentSet,
      });
      setRows(data);
      setDraftById({});
    } catch {
      setError("Unable to load availability from schedule view.");
    } finally {
      setLoadingRows(false);
    }
  }

  const primaryButtonClass =
    "rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-40";

  const selectClass =
    "w-full rounded border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800 outline-none transition focus:border-indigo-500 focus:ring-2 focus:ring-indigo-200";

  return (
    <section className="space-y-5">
      <h2 className="text-2xl font-semibold tracking-tight">Resource Schedule Page</h2>

      {error && (
        <div className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700">{error}</div>
      )}

      <div className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-5">
          <div>
            <label className="mb-1 block text-xs font-medium uppercase tracking-wide text-slate-500">Region</label>
            <select className={selectClass} value={region} onChange={(e) => setRegion(e.target.value)}>
              <option value="">All</option>
              {regionsLov.map((value) => (
                <option key={value} value={value}>
                  {value}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium uppercase tracking-wide text-slate-500">
              Department Class
            </label>
            <select
              className={selectClass}
              value={departmentClass}
              onChange={(e) => setDepartmentClass(e.target.value)}
            >
              <option value="">All</option>
              {departmentClassesLov.map((value) => (
                <option key={value} value={value}>
                  {value}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium uppercase tracking-wide text-slate-500">Resource</label>
            <select className={selectClass} value={resource} onChange={(e) => setResource(e.target.value)}>
              <option value="">All</option>
              {resourcesLov.map((value) => (
                <option key={value} value={value}>
                  {value}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium uppercase tracking-wide text-slate-500">Org</label>
            <select className={selectClass} value={org} onChange={(e) => setOrg(e.target.value)}>
              <option value="">All</option>
              {orgsLov.map((value) => (
                <option key={value} value={value}>
                  {value}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium uppercase tracking-wide text-slate-500">
              Equipment Set
            </label>
            <select className={selectClass} value={equipmentSet} onChange={(e) => setEquipmentSet(e.target.value)}>
              <option value="">All</option>
              {equipmentSetsLov.map((value) => (
                <option key={value} value={value}>
                  {value}
                </option>
              ))}
            </select>
          </div>
        </div>

        <div className="mt-4">
          <button
            type="button"
            className={primaryButtonClass}
            disabled={loadingLovs || loadingRows || savingId !== null}
            onClick={() => {
              void loadAvailability();
            }}
          >
            {loadingRows ? "Loading..." : "Load Availability"}
          </button>
        </div>
      </div>

      <div className="rounded-lg border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 px-4 py-3">
          <span className="text-sm font-semibold text-slate-700">Availability Gantt</span>

          <div className="flex flex-wrap items-center gap-3">
            <label className="flex items-center gap-2 text-xs font-medium text-slate-500">
              Period Range
              <select
                className="rounded border border-slate-300 bg-white px-2 py-1 text-xs text-slate-700 outline-none focus:border-indigo-500"
                value={rangeMonths}
                onChange={(e) => setRangeMonths(Number(e.target.value) as RangeMonths)}
              >
                <option value={1}>1 Month</option>
                <option value={2}>2 Months</option>
                <option value={3}>3 Months</option>
                <option value={6}>6 Months</option>
              </select>
            </label>

            <div className="inline-flex overflow-hidden rounded border border-slate-300">
              <button
                type="button"
                className={`px-3 py-1 text-xs font-medium ${
                  periodMode === "day" ? "bg-indigo-600 text-white" : "bg-white text-slate-600 hover:bg-slate-50"
                }`}
                onClick={() => setPeriodMode("day")}
              >
                Daily
              </button>
              <button
                type="button"
                className={`px-3 py-1 text-xs font-medium ${
                  periodMode === "week" ? "bg-indigo-600 text-white" : "bg-white text-slate-600 hover:bg-slate-50"
                }`}
                onClick={() => setPeriodMode("week")}
              >
                Weekly
              </button>
              <button
                type="button"
                className={`px-3 py-1 text-xs font-medium ${
                  periodMode === "month" ? "bg-indigo-600 text-white" : "bg-white text-slate-600 hover:bg-slate-50"
                }`}
                onClick={() => setPeriodMode("month")}
              >
                Monthly
              </button>
            </div>
          </div>
        </div>

        {rows.length === 0 ? (
          <div className="px-4 py-6 text-sm text-slate-500">No rows loaded. Use Load Availability.</div>
        ) : (
          <div className="overflow-auto px-4 py-3">
            <div className="min-w-[900px] space-y-3">
              <div className="grid grid-cols-[300px_1fr] items-center gap-3">
                <div />
                <div className="relative h-6" style={{ width: totalWidth }}>
                  {monthHeadings.map((heading) => {
                    const clampedStart = Math.max(heading.startMs, chartBounds.minMs);
                    const clampedEnd = Math.min(heading.endMs, chartBounds.maxMs);
                    const left = ((clampedStart - chartBounds.minMs) / dayMs) * dayWidthPx;
                    const width = Math.max(((clampedEnd - clampedStart) / dayMs) * dayWidthPx, 2);

                    return (
                      <div
                        key={heading.startMs}
                        className="absolute top-0 h-full truncate border-l border-slate-300 pl-1 text-xs font-semibold text-slate-700"
                        style={{ left, width }}
                      >
                        {heading.label}
                      </div>
                    );
                  })}
                </div>
              </div>

              <div className="grid grid-cols-[300px_1fr] items-center gap-3">
                <div />
                <div className="relative h-8" style={{ width: totalWidth }}>
                  {weekendBands.map((band) => {
                    const left = ((band.startMs - chartBounds.minMs) / dayMs) * dayWidthPx;
                    return (
                      <div
                        key={`weekend-${band.startMs}`}
                        className="absolute top-0 h-full bg-slate-200/60"
                        style={{ left, width: dayWidthPx }}
                      />
                    );
                  })}

                  {periods.map((period) => {
                    const clampedStart = Math.max(period.startMs, chartBounds.minMs);
                    const clampedEnd = Math.min(period.endMs, chartBounds.maxMs);
                    const left = ((clampedStart - chartBounds.minMs) / dayMs) * dayWidthPx;
                    const width = Math.max(((clampedEnd - clampedStart) / dayMs) * dayWidthPx, 2);

                    return (
                      <div
                        key={period.startMs}
                        className={`absolute top-0 h-full truncate border-l border-slate-200 pl-1 text-[11px] font-medium uppercase tracking-wide ${
                          period.isWeekend ? "text-slate-400" : "text-slate-500"
                        }`}
                        style={{ left, width }}
                      >
                        {period.label}
                      </div>
                    );
                  })}
                </div>
              </div>

              <div className="grid grid-cols-[300px_1fr] items-center gap-3">
                <div />
                <div className="relative h-5" style={{ width: totalWidth }}>
                  {dayLetters.map((letter) => {
                    const left = ((letter.startMs - chartBounds.minMs) / dayMs) * dayWidthPx;
                    return (
                      <div
                        key={letter.startMs}
                        className={`absolute top-0 h-full text-center text-[11px] font-medium ${
                          letter.isWeekend ? "text-slate-400" : "text-slate-500"
                        }`}
                        style={{ left, width: dayWidthPx }}
                      >
                        {letter.label}
                      </div>
                    );
                  })}
                </div>
              </div>

              {rows.map((row) => {
                const sourceStart = toDateValue(row.startDate);
                const sourceEnd = toDateValue(row.endDate);
                if (!sourceStart || !sourceEnd) {
                  return null;
                }

                const draft = draftById[row.toolSchedId];
                const startMs = draft?.startMs ?? sourceStart.getTime();
                const endMs = draft?.endMs ?? sourceEnd.getTime();
                const left = ((startMs - chartBounds.minMs) / dayMs) * dayWidthPx;
                const width = Math.max(((endMs - startMs) / dayMs) * dayWidthPx, 6);

                return (
                  <div key={row.toolSchedId} className="grid grid-cols-[300px_1fr] items-center gap-3">
                    <div className="truncate text-sm font-medium text-slate-700">{row.rowIdentifier}</div>

                    <div className="relative h-10 rounded border border-slate-200 bg-slate-50" style={{ width: totalWidth }}>
                      {weekendBands.map((band) => {
                        const bandLeft = ((band.startMs - chartBounds.minMs) / dayMs) * dayWidthPx;
                        return (
                          <div
                            key={`weekend-${band.startMs}`}
                            className="absolute top-0 h-full bg-slate-200/60"
                            style={{ left: bandLeft, width: dayWidthPx }}
                          />
                        );
                      })}

                      <div
                        title={tooltipText(row)}
                        className="absolute top-1.5 h-7 rounded bg-indigo-500/90 text-white shadow"
                        style={{ left, width }}
                      >
                        <button
                          type="button"
                          aria-label="Adjust start date"
                          className="absolute left-0 top-0 h-full w-2 cursor-ew-resize rounded-l bg-indigo-700/70"
                          onMouseDown={(event) => {
                            event.preventDefault();
                            setDragState({
                              toolSchedId: row.toolSchedId,
                              edge: "start",
                              startX: event.clientX,
                              originalStartMs: startMs,
                              originalEndMs: endMs,
                            });
                          }}
                        />

                        <button
                          type="button"
                          aria-label="Adjust end date"
                          className="absolute right-0 top-0 h-full w-2 cursor-ew-resize rounded-r bg-indigo-700/70"
                          onMouseDown={(event) => {
                            event.preventDefault();
                            setDragState({
                              toolSchedId: row.toolSchedId,
                              edge: "end",
                              startX: event.clientX,
                              originalStartMs: startMs,
                              originalEndMs: endMs,
                            });
                          }}
                        />

                        <div className="truncate px-3 py-1 text-xs font-medium">
                          {formatDate(toIsoWithoutTime(startMs))} - {formatDate(toIsoWithoutTime(endMs))}
                          {savingId === row.toolSchedId && <span> Saving...</span>}
                        </div>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        )}
      </div>
    </section>
  );
}
