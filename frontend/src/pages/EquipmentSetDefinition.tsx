import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useAppDispatch, useAppSelector } from "../app/hooks";
import {
  clearFilters,
  loadLovs,
  openCreate,
  openEdit,
  searchEquipment,
} from "../features/equipment/equipmentSlice";
import SearchPanel from "../components/equipment/SearchPanel";
import EquipmentTable from "../components/equipment/EquipmentTable";
import EquipmentFormModal from "../components/equipment/EquipmentFormModal";

export default function EquipmentSetDefinition() {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { rows, selectedEmId, error } = useAppSelector((s) => s.equipment);

  // Set the page title and load LOVs + first page on open.
  useEffect(() => {
    document.title = "ADS - Equipment Set Definition";
    dispatch(loadLovs());
    dispatch(searchEquipment(1));
  }, [dispatch]);

  const selectedRow = rows.find((r) => r.emId === selectedEmId) ?? null;

  const buttonClass =
    "rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-40";
  const secondaryButtonClass =
    "rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50";

  return (
    <section className="space-y-5">
      <h2 className="text-2xl font-semibold tracking-tight">ADS - Equipment Set Definition</h2>

      {error && (
        <div className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700">{error}</div>
      )}

      <SearchPanel />

      <div className="flex flex-wrap gap-2">
        <button type="button" className={buttonClass} onClick={() => dispatch(searchEquipment(1))}>
          Load Definition
        </button>
        <button type="button" className={secondaryButtonClass} onClick={() => dispatch(openCreate())}>
          Add
        </button>
        <button
          type="button"
          className={secondaryButtonClass}
          disabled={!selectedRow}
          onClick={() => selectedRow && dispatch(openEdit(selectedRow))}
        >
          Edit
        </button>
        <button type="button" className={secondaryButtonClass} onClick={() => dispatch(clearFilters())}>
          Clear
        </button>
        <button
          type="button"
          className={secondaryButtonClass}
          onClick={() => navigate("/create-equipment-set")}
        >
          Create New Equipment Set
        </button>
      </div>

      <EquipmentTable />
      <EquipmentFormModal />
    </section>
  );
}
