import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useAppDispatch, useAppSelector } from "../app/hooks";
import {
  loadDeptRes,
  loadEquipmentSetLov,
  openCreateHeader,
  openEditResources,
  setFilterEquipmentSet,
} from "../features/equipmentSet/equipmentSetSlice";
import CreateEquipmentSetModal from "../components/equipmentSet/CreateEquipmentSetModal";
import EditResourcesModal from "../components/equipmentSet/EditResourcesModal";

export default function CreateEquipmentSet() {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { deptRes, status, error, filterEquipmentSet, equipmentSetLov } = useAppSelector(
    (s) => s.equipmentSetBuilder,
  );

  useEffect(() => {
    document.title = "Available ADS Equipment Set";
    dispatch(loadEquipmentSetLov());
    dispatch(loadDeptRes());
  }, [dispatch]);

  const primaryBtn =
    "rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-40";
  const secondaryBtn =
    "rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50";

  return (
    <section className="space-y-5">
      <h2 className="text-2xl font-semibold tracking-tight">Available ADS Equipment Set</h2>

      {error && (
        <div className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700">{error}</div>
      )}

      {/* Filter + actions */}
      <div className="flex flex-wrap items-end gap-3 rounded-lg border border-slate-200 bg-white p-5">
        <label className="flex flex-col gap-1">
          <span className="text-xs font-medium text-slate-600">Equipment Set</span>
          <select
            className="min-w-56 rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
            value={filterEquipmentSet}
            onChange={(e) => dispatch(setFilterEquipmentSet(e.target.value))}
          >
            <option value="">-- Any --</option>
            {equipmentSetLov.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
        </label>
        <button type="button" className={primaryBtn} onClick={() => dispatch(loadDeptRes())}>
          Load
        </button>
        <div className="flex-1" />
        <button type="button" className={secondaryBtn} onClick={() => dispatch(openCreateHeader())}>
          Add
        </button>
        <button type="button" className={secondaryBtn} onClick={() => navigate("/equipment-set-definition")}>
          Back
        </button>
      </div>

      {/* Data table */}
      <section className="rounded-lg border border-slate-200 bg-white">
        <div className="flex items-center justify-between border-b border-slate-200 px-4 py-3">
          <h3 className="text-sm font-semibold text-slate-700">Available ADS Equipment Set</h3>
          <span className="text-xs text-slate-500">
            {status === "loading" ? "Loading…" : `${deptRes.length} rows`}
          </span>
        </div>
        <div className="overflow-x-auto">
          <table className="min-w-full text-left text-sm">
            <thead className="bg-slate-100 text-xs uppercase tracking-wide text-slate-500">
              <tr>
                <th className="px-3 py-2 font-semibold">Equipment Set</th>
                <th className="px-3 py-2 font-semibold">Department Class</th>
                <th className="px-3 py-2 font-semibold">Associated Resources</th>
                <th className="px-3 py-2 font-semibold text-center">Edit Resource</th>
              </tr>
            </thead>
            <tbody>
              {deptRes.length === 0 && (
                <tr>
                  <td colSpan={4} className="px-3 py-8 text-center text-slate-400">
                    No records
                  </td>
                </tr>
              )}
              {deptRes.map((row, idx) => (
                <tr key={`${row.equipmentSet}-${idx}`} className="border-t border-slate-100 hover:bg-slate-50">
                  <td className="px-3 py-2 text-slate-700">{row.equipmentSet}</td>
                  <td className="px-3 py-2 text-slate-700">{row.departmentClass}</td>
                  <td className="px-3 py-2 text-slate-700">{row.resourceCode}</td>
                  <td className="px-3 py-2 text-center">
                    <button
                      type="button"
                      title="Edit resources"
                      onClick={() => row.equipmentSet && dispatch(openEditResources(row.equipmentSet))}
                      className="rounded bg-indigo-600 px-2 py-1 text-sm font-bold leading-none text-white hover:bg-indigo-700"
                    >
                      +
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <CreateEquipmentSetModal />
      <EditResourcesModal />
    </section>
  );
}
