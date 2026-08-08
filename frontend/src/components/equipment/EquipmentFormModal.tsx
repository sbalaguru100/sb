import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../app/hooks";
import { closeModal, submitCreate, submitUpdate } from "../../features/equipment/equipmentSlice";
import {
  EQUIPMENT_STATUS_OPTIONS,
  type EquipmentMasterInput,
} from "../../api/equipmentApi";

type FormState = {
  equipmentSet: string;
  equipmentStatus: string;
  equipment: string;
  equipment2: string;
  other1: string;
  other2: string;
  other3: string;
  other4: string;
  notes: string;
  maintenanceOrg: string;
  maintenanceStartDate: string;
  maintenanceEndDate: string;
};

const emptyForm: FormState = {
  equipmentSet: "",
  equipmentStatus: "",
  equipment: "",
  equipment2: "",
  other1: "",
  other2: "",
  other3: "",
  other4: "",
  notes: "",
  maintenanceOrg: "",
  maintenanceStartDate: "",
  maintenanceEndDate: "",
};

const toNull = (v: string): string | null => (v.trim() === "" ? null : v);
const dateOnly = (v: string | null): string => (v ? v.slice(0, 10) : "");

export default function EquipmentFormModal() {
  const dispatch = useAppDispatch();
  const { modalMode, editRow, saving, lovs } = useAppSelector((s) => s.equipment);
  const [form, setForm] = useState<FormState>(emptyForm);

  const isEdit = modalMode === "edit";

  // Seed the form when the modal opens (blank for create, row values for edit).
  useEffect(() => {
    if (modalMode === "edit" && editRow) {
      setForm({
        equipmentSet: editRow.equipmentSet ?? "",
        equipmentStatus: editRow.equipmentStatus ?? "",
        equipment: editRow.equipment ?? "",
        equipment2: editRow.equipment2 ?? "",
        other1: editRow.other1 ?? "",
        other2: editRow.other2 ?? "",
        other3: editRow.other3 ?? "",
        other4: editRow.other4 ?? "",
        notes: editRow.notes ?? "",
        maintenanceOrg: editRow.maintenanceOrg ?? "",
        maintenanceStartDate: dateOnly(editRow.maintenanceStartDate),
        maintenanceEndDate: dateOnly(editRow.maintenanceEndDate),
      });
    } else if (modalMode === "create") {
      setForm(emptyForm);
    }
  }, [modalMode, editRow]);

  if (modalMode === null) return null;

  const set = (field: keyof FormState) => (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>,
  ) => setForm((f) => ({ ...f, [field]: e.target.value }));

  const handleSave = () => {
    const input: EquipmentMasterInput = {
      equipmentSet: toNull(form.equipmentSet),
      equipmentStatus: toNull(form.equipmentStatus),
      equipment: toNull(form.equipment),
      equipment2: toNull(form.equipment2),
      other1: toNull(form.other1),
      other2: toNull(form.other2),
      other3: toNull(form.other3),
      other4: toNull(form.other4),
      notes: toNull(form.notes),
      maintenanceOrg: toNull(form.maintenanceOrg),
      maintenanceStartDate: toNull(form.maintenanceStartDate),
      maintenanceEndDate: toNull(form.maintenanceEndDate),
    };

    if (isEdit && editRow) {
      dispatch(submitUpdate({ emId: editRow.emId, input }));
    } else {
      dispatch(submitCreate(input));
    }
  };

  const selectField = (label: string, field: keyof FormState, options: string[]) => (
    <label className="flex flex-col gap-1">
      <span className="text-xs font-medium text-slate-600">{label}</span>
      <select
        className="rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
        value={form[field]}
        onChange={set(field)}
      >
        <option value="">-- Select --</option>
        {options.map((o) => (
          <option key={o} value={o}>
            {o}
          </option>
        ))}
      </select>
    </label>
  );

  const textField = (label: string, field: keyof FormState, type = "text") => (
    <label className="flex flex-col gap-1">
      <span className="text-xs font-medium text-slate-600">{label}</span>
      <input
        type={type}
        className="rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
        value={form[field]}
        onChange={set(field)}
      />
    </label>
  );

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-lg bg-white shadow-xl">
        <div className="border-b border-slate-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-slate-900">
            {isEdit ? "Modify Equipment Master" : "Create Equipment Master"}
          </h2>
        </div>

        <div className="grid grid-cols-1 gap-4 px-6 py-5 md:grid-cols-2">
          {selectField("Equipment Set", "equipmentSet", lovs.equipmentSets)}
          {selectField("Equipment Status", "equipmentStatus", [...EQUIPMENT_STATUS_OPTIONS])}
          {selectField("Head Equipment", "equipment", lovs.headEquipment)}
          {selectField("Mold Equipment", "equipment2", lovs.moldEquipment)}
          {textField("Other 1", "other1")}
          {textField("Other 2", "other2")}
          {textField("Other 3", "other3")}
          {textField("Other 4", "other4")}
          {textField("Maintenance Org", "maintenanceOrg")}
          {textField("Maintenance Start Date", "maintenanceStartDate", "date")}
          {textField("Maintenance End Date", "maintenanceEndDate", "date")}
          <label className="flex flex-col gap-1 md:col-span-2">
            <span className="text-xs font-medium text-slate-600">Notes</span>
            <textarea
              className="rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
              rows={2}
              value={form.notes}
              onChange={set("notes")}
            />
          </label>
        </div>

        <div className="flex justify-end gap-2 border-t border-slate-200 px-6 py-4">
          <button
            type="button"
            onClick={() => setForm(emptyForm)}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Clear
          </button>
          <button
            type="button"
            onClick={() => dispatch(closeModal())}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Cancel
          </button>
          <button
            type="button"
            onClick={handleSave}
            disabled={saving}
            className="rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-50"
          >
            {saving ? "Saving…" : "Save"}
          </button>
        </div>
      </div>
    </div>
  );
}
