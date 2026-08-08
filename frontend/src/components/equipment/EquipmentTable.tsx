import { useAppDispatch, useAppSelector } from "../../app/hooks";
import { PAGE_SIZE, searchEquipment, selectRow } from "../../features/equipment/equipmentSlice";
import type { EquipmentSetRow } from "../../api/equipmentApi";

const columns: { header: string; accessor: (r: EquipmentSetRow) => string | number | null }[] = [
  { header: "Plant", accessor: (r) => r.plant },
  { header: "Department Class", accessor: (r) => r.departmentClass },
  { header: "Equipment Status", accessor: (r) => r.equipmentStatus },
  { header: "Equipment Set", accessor: (r) => r.equipmentSet },
  { header: "Head Equipment", accessor: (r) => r.equipment },
  { header: "Mold Equipment", accessor: (r) => r.equipment2 },
  { header: "Other 1", accessor: (r) => r.other1 },
  { header: "Other 2", accessor: (r) => r.other2 },
  { header: "Other 3", accessor: (r) => r.other3 },
  { header: "Other 4", accessor: (r) => r.other4 },
  { header: "Notes", accessor: (r) => r.notes },
  { header: "Maintenance Org", accessor: (r) => r.maintenanceOrg },
  { header: "Maintenance Start", accessor: (r) => formatDate(r.maintenanceStartDate) },
  { header: "Maintenance End", accessor: (r) => formatDate(r.maintenanceEndDate) },
];

function formatDate(value: string | null): string | null {
  if (!value) return null;
  return value.slice(0, 10); // ISO yyyy-MM-dd
}

export default function EquipmentTable() {
  const dispatch = useAppDispatch();
  const { rows, total, page, status, selectedEmId } = useAppSelector((s) => s.equipment);

  const from = total === 0 ? 0 : (page - 1) * PAGE_SIZE + 1;
  const to = Math.min(page * PAGE_SIZE, total);
  const lastPage = Math.max(1, Math.ceil(total / PAGE_SIZE));

  return (
    <section className="rounded-lg border border-slate-200 bg-white">
      <div className="flex items-center justify-between border-b border-slate-200 px-4 py-3">
        <h3 className="text-sm font-semibold text-slate-700">Equipment Set Data</h3>
        <span className="text-xs text-slate-500">
          {status === "loading" ? "Loading…" : `Showing ${from}–${to} of ${total}`}
        </span>
      </div>

      <div className="overflow-x-auto">
        <table className="min-w-full text-left text-sm">
          <thead className="bg-slate-100 text-xs uppercase tracking-wide text-slate-500">
            <tr>
              {columns.map((c) => (
                <th key={c.header} className="whitespace-nowrap px-3 py-2 font-semibold">
                  {c.header}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && (
              <tr>
                <td colSpan={columns.length} className="px-3 py-8 text-center text-slate-400">
                  No records
                </td>
              </tr>
            )}
            {rows.map((row, idx) => {
              const isSelected = row.emId === selectedEmId;
              return (
                <tr
                  key={`${row.emId}-${idx}`}
                  onClick={() => dispatch(selectRow(row.emId))}
                  className={[
                    "cursor-pointer border-t border-slate-100",
                    isSelected ? "bg-indigo-100" : "hover:bg-slate-50",
                  ].join(" ")}
                >
                  {columns.map((c) => (
                    <td key={c.header} className="whitespace-nowrap px-3 py-2 text-slate-700">
                      {c.accessor(row) ?? ""}
                    </td>
                  ))}
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>

      <div className="flex items-center justify-between border-t border-slate-200 px-4 py-3">
        <button
          type="button"
          onClick={() => dispatch(searchEquipment(page - 1))}
          disabled={page <= 1 || status === "loading"}
          className="rounded border border-slate-300 px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
        >
          ← Previous
        </button>
        <span className="text-xs text-slate-500">
          Page {page} of {lastPage}
        </span>
        <button
          type="button"
          onClick={() => dispatch(searchEquipment(page + 1))}
          disabled={page >= lastPage || status === "loading"}
          className="rounded border border-slate-300 px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
        >
          Next →
        </button>
      </div>
    </section>
  );
}
