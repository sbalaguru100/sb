import { createAsyncThunk, createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { RootState } from "../../app/store";
import {
  createEquipmentMaster,
  getDepartmentClasses,
  getEquipmentSetsLov,
  getHeadEquipment,
  getMoldEquipment,
  getPlants,
  getResources,
  searchEquipmentSets,
  updateEquipmentMaster,
  type EquipmentMasterInput,
  type EquipmentSearchFilters,
  type EquipmentSetRow,
} from "../../api/equipmentApi";

export const PAGE_SIZE = 15;

type Status = "idle" | "loading" | "succeeded" | "failed";
export type ModalMode = "create" | "edit" | null;

interface LovState {
  plants: string[];
  departmentClasses: string[];
  resources: string[];
  equipmentSets: string[];
  headEquipment: string[];
  moldEquipment: string[];
}

interface EquipmentState {
  filters: EquipmentSearchFilters;
  rows: EquipmentSetRow[];
  total: number;
  page: number;
  status: Status;
  error: string | null;
  selectedEmId: number | null;
  lovs: LovState;
  modalMode: ModalMode;
  editRow: EquipmentSetRow | null;
  saving: boolean;
}

const emptyFilters: EquipmentSearchFilters = {};

const initialState: EquipmentState = {
  filters: { ...emptyFilters },
  rows: [],
  total: 0,
  page: 1,
  status: "idle",
  error: null,
  selectedEmId: null,
  lovs: {
    plants: [],
    departmentClasses: [],
    resources: [],
    equipmentSets: [],
    headEquipment: [],
    moldEquipment: [],
  },
  modalMode: null,
  editRow: null,
  saving: false,
};

// Search using the current filters in state, for the given page.
export const searchEquipment = createAsyncThunk(
  "equipment/search",
  async (page: number, { getState }) => {
    const { equipment } = getState() as RootState;
    return searchEquipmentSets(equipment.filters, page, PAGE_SIZE);
  },
);

export const loadLovs = createAsyncThunk("equipment/loadLovs", async () => {
  const [plants, resources, equipmentSets, headEquipment, moldEquipment] = await Promise.all([
    getPlants(),
    getResources(),
    getEquipmentSetsLov(),
    getHeadEquipment(),
    getMoldEquipment(),
  ]);
  return { plants, resources, equipmentSets, headEquipment, moldEquipment };
});

export const loadDepartmentClasses = createAsyncThunk(
  "equipment/loadDepartmentClasses",
  async (plant: string | undefined) => getDepartmentClasses(plant),
);

export const submitCreate = createAsyncThunk(
  "equipment/create",
  async (input: EquipmentMasterInput, { dispatch, getState }) => {
    await createEquipmentMaster(input);
    const { equipment } = getState() as RootState;
    await dispatch(searchEquipment(equipment.page));
  },
);

export const submitUpdate = createAsyncThunk(
  "equipment/update",
  async ({ emId, input }: { emId: number; input: EquipmentMasterInput }, { dispatch, getState }) => {
    await updateEquipmentMaster(emId, input);
    const { equipment } = getState() as RootState;
    await dispatch(searchEquipment(equipment.page));
  },
);

const equipmentSlice = createSlice({
  name: "equipment",
  initialState,
  reducers: {
    setFilter(state, action: PayloadAction<{ field: keyof EquipmentSearchFilters; value: string }>) {
      const { field, value } = action.payload;
      if (value) {
        state.filters[field] = value;
      } else {
        delete state.filters[field];
      }
    },
    clearFilters(state) {
      state.filters = { ...emptyFilters };
      state.lovs.departmentClasses = [];
    },
    selectRow(state, action: PayloadAction<number>) {
      state.selectedEmId = action.payload;
    },
    openCreate(state) {
      state.modalMode = "create";
      state.editRow = null;
    },
    openEdit(state, action: PayloadAction<EquipmentSetRow>) {
      state.modalMode = "edit";
      state.editRow = action.payload;
    },
    closeModal(state) {
      state.modalMode = null;
      state.editRow = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(searchEquipment.pending, (state) => {
        state.status = "loading";
        state.error = null;
      })
      .addCase(searchEquipment.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.rows = action.payload.items;
        state.total = action.payload.total;
        state.page = action.payload.page;
        // Clear selection if the selected row is no longer on the page.
        if (!action.payload.items.some((r) => r.emId === state.selectedEmId)) {
          state.selectedEmId = null;
        }
      })
      .addCase(searchEquipment.rejected, (state, action) => {
        state.status = "failed";
        state.error = action.error.message ?? "Search failed";
      })
      .addCase(loadLovs.fulfilled, (state, action) => {
        state.lovs.plants = action.payload.plants;
        state.lovs.resources = action.payload.resources;
        state.lovs.equipmentSets = action.payload.equipmentSets;
        state.lovs.headEquipment = action.payload.headEquipment;
        state.lovs.moldEquipment = action.payload.moldEquipment;
      })
      .addCase(loadDepartmentClasses.fulfilled, (state, action) => {
        state.lovs.departmentClasses = action.payload;
      })
      .addCase(submitCreate.pending, (state) => {
        state.saving = true;
      })
      .addCase(submitCreate.fulfilled, (state) => {
        state.saving = false;
        state.modalMode = null;
        state.editRow = null;
      })
      .addCase(submitCreate.rejected, (state, action) => {
        state.saving = false;
        state.error = action.error.message ?? "Create failed";
      })
      .addCase(submitUpdate.pending, (state) => {
        state.saving = true;
      })
      .addCase(submitUpdate.fulfilled, (state) => {
        state.saving = false;
        state.modalMode = null;
        state.editRow = null;
      })
      .addCase(submitUpdate.rejected, (state, action) => {
        state.saving = false;
        state.error = action.error.message ?? "Update failed";
      });
  },
});

export const { setFilter, clearFilters, selectRow, openCreate, openEdit, closeModal } =
  equipmentSlice.actions;
export default equipmentSlice.reducer;
