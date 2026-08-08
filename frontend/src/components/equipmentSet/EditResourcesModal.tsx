import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../app/hooks";
import {
  addResourceThunk,
  closeEditResources,
  deleteResourceThunk,
  loadResourceLov,
  loadResources,
  updateResourceThunk,
} from "../../features/equipmentSet/equipmentSetSlice";

export default function EditResourcesModal() {
  const dispatch = useAppDispatch();
  const { editResourcesFor, resources, resourceLov } = useAppSelector((s) => s.equipmentSetBuilder);
  const [newResource, setNewResource] = useState("");

  const equipmentSet = editResourcesFor;

  // Load the set's resources + LOV when the modal opens.
  useEffect(() => {
    if (equipmentSet) {
      dispatch(loadResources(equipmentSet));
      dispatch(loadResourceLov(equipmentSet));
      setNewResource("");
    }
  }, [dispatch, equipmentSet]);

  if (!equipmentSet) return null;

  const handleAdd = () => {
    if (newResource) {
      dispatch(addResourceThunk({ equipmentSet, resource1: newResource })).then(() => setNewResource(""));
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="max-h-[90vh] w-full max-w-2xl overflow-y-auto rounded-lg bg-white shadow-xl">
        <div className="border-b border-slate-200 px-6 py-4">
          <h2 className="text-lg font-semibold text-slate-900">Edit Resources</h2>
          <p className="text-xs text-slate-500">Equipment Set: {equipmentSet}</p>
        </div>

        {/* Add new resource */}
        <div className="flex items-end gap-2 border-b border-slate-200 px-6 py-4">
          <label className="flex flex-1 flex-col gap-1">
            <span className="text-xs font-medium text-slate-600">New Resource</span>
            <select
              className="rounded border border-slate-300 bg-white px-2 py-1.5 text-sm focus:border-indigo-500 focus:outline-none"
              value={newResource}
              onChange={(e) => setNewResource(e.target.value)}
            >
              <option value="">-- Select --</option>
              {resourceLov.map((r) => (
                <option key={r} value={r}>
                  {r}
                </option>
              ))}
            </select>
          </label>
          <button
            type="button"
            onClick={handleAdd}
            disabled={!newResource}
            className="rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-50"
          >
            Add
          </button>
          <button
            type="button"
            onClick={() => setNewResource("")}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Clear
          </button>
        </div>

        {/* Resource list */}
        <div className="px-6 py-4">
          <table className="min-w-full text-left text-sm">
            <thead className="bg-slate-100 text-xs uppercase tracking-wide text-slate-500">
              <tr>
                <th className="px-3 py-2 font-semibold">Equipment Set</th>
                <th className="px-3 py-2 font-semibold">Resource Code</th>
                <th className="px-3 py-2 font-semibold text-center">Remove</th>
              </tr>
            </thead>
            <tbody>
              {resources.length === 0 && (
                <tr>
                  <td colSpan={3} className="px-3 py-6 text-center text-slate-400">
                    No resources
                  </td>
                </tr>
              )}
              {resources.map((row) => (
                <tr key={row.esId} className="border-t border-slate-100">
                  <td className="px-3 py-2 text-slate-700">{row.equipmentSet}</td>
                  <td className="px-3 py-2">
                    <select
                      className="rounded border border-slate-300 bg-white px-2 py-1 text-sm focus:border-indigo-500 focus:outline-none"
                      value={row.resource1 ?? ""}
                      onChange={(e) =>
                        dispatch(
                          updateResourceThunk({
                            esId: row.esId,
                            resource1: e.target.value,
                            equipmentSet,
                          }),
                        )
                      }
                    >
                      {/* Ensure the current value is selectable even if not in the LOV. */}
                      {row.resource1 && !resourceLov.includes(row.resource1) && (
                        <option value={row.resource1}>{row.resource1}</option>
                      )}
                      {resourceLov.map((r) => (
                        <option key={r} value={r}>
                          {r}
                        </option>
                      ))}
                    </select>
                  </td>
                  <td className="px-3 py-2 text-center">
                    <button
                      type="button"
                      title="Delete resource"
                      onClick={() => dispatch(deleteResourceThunk({ esId: row.esId, equipmentSet }))}
                      className="rounded px-2 py-1 text-sm font-bold text-red-600 hover:bg-red-50"
                    >
                      ✕
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <div className="flex justify-start border-t border-slate-200 px-6 py-4">
          <button
            type="button"
            onClick={() => dispatch(closeEditResources())}
            className="rounded border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            Back
          </button>
        </div>
      </div>
    </div>
  );
}
