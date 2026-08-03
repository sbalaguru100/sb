import { useEffect } from "react";
import { useAppDispatch, useAppSelector } from "../../app/hooks";
import {
  loadDepartmentClasses,
  setFilter,
} from "../../features/equipment/equipmentSlice";
import { EQUIPMENT_STATUS_OPTIONS, type EquipmentSearchFilters } from "../../api/equipmentApi";

export default function SearchPanel() {
  const dispatch = useAppDispatch();
  const filters = useAppSelector((s) => s.equipment.filters);
  const lovs = useAppSelector((s) => s.equipment.lovs);

  // Department Class options depend on the selected Plant.
  useEffect(() => {
    dispatch(loadDepartmentClasses(filters.plant));
  }, [dispatch, filters.plant]);

  const field = (label: string, fieldName: keyof EquipmentSearchFilters, options: string[]) => (
    <label className="flex items-center gap-3">
      <span className="w-40 shrink-0 text-sm font-medium text-slate-700">{label}</span>
      <select
        className="flex-1 rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
        value={filters[fieldName] ?? ""}
        onChange={(e) => {
          dispatch(setFilter({ field: fieldName, value: e.target.value }));
          // Reset dependent Department Class when Plant changes.
          if (fieldName === "plant") {
            dispatch(setFilter({ field: "departmentClass", value: "" }));
          }
        }}
      >
        <option value="">-- Any --</option>
        {options.map((o) => (
          <option key={o} value={o}>
            {o}
          </option>
        ))}
      </select>
    </label>
  );

  return (
    <section className="rounded-lg border border-slate-200 bg-white p-5">
      <h3 className="mb-4 text-sm font-semibold uppercase tracking-wide text-slate-500">Search</h3>
      <div className="grid grid-cols-1 gap-x-8 gap-y-3 md:grid-cols-2">
        {field("Plant", "plant", lovs.plants)}
        {field("Equipment Set", "equipmentSet", lovs.equipmentSets)}
        {field("Department Class", "departmentClass", lovs.departmentClasses)}
        {field("Resource", "resource", lovs.resources)}
        {field("Head Equipment", "headEquipment", lovs.headEquipment)}
        {field("Mold Equipment", "moldEquipment", lovs.moldEquipment)}
        {field("Equipment Status", "equipmentStatus", [...EQUIPMENT_STATUS_OPTIONS])}
      </div>
    </section>
  );
}
