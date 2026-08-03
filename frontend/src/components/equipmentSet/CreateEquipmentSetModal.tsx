import { useState } from "react";
import { useAppDispatch, useAppSelector } from "../../app/hooks";
import { closeCreateHeader, createHeaderThunk } from "../../features/equipmentSet/equipmentSetSlice";

export default function CreateEquipmentSetModal() {
  const dispatch = useAppDispatch();
  const { createHeaderOpen, saving } = useAppSelector((s) => s.equipmentSetBuilder);
  const [equipmentSet, setEquipmentSet] = useState("");

  if (!createHeaderOpen) return null;

  const handleSave = () => {
    if (equipmentSet.trim()) {
      dispatch(createHeaderThunk(equipmentSet.trim())).then(() => setEquipmentSet(""));
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-md rounded-lg bg-white shadow-xl">
        <div className="border-b border-slate-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-slate-900">Create new ADS Equipment Set</h2>
        </div>

        <div className="px-6 py-5">
          <label className="flex flex-col gap-1">
            <span className="text-xs font-medium text-slate-600">Equipment Set</span>
            <input
              type="text"
              autoFocus
              className="rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
              value={equipmentSet}
              onChange={(e) => setEquipmentSet(e.target.value)}
            />
          </label>
        </div>

        <div className="flex justify-end gap-2 border-t border-slate-200 px-6 py-4">
          <button
            type="button"
            onClick={() => setEquipmentSet("")}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Clear
          </button>
          <button
            type="button"
            onClick={() => dispatch(closeCreateHeader())}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Close
          </button>
          <button
            type="button"
            onClick={handleSave}
            disabled={saving || !equipmentSet.trim()}
            className="rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-50"
          >
            {saving ? "Saving…" : "Save"}
          </button>
        </div>
      </div>
    </div>
  );
}
