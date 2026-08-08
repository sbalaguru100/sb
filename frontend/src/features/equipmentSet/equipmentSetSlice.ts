import { createAsyncThunk, createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { RootState } from "../../app/store";
import {
  addResource,
  createEquipmentSet,
  deleteResource,
  getDeptRes,
  getEquipmentSetLov,
  getResourceLov,
  getResources,
  updateResource,
  type EquipmentSetDeptResRow,
  type EquipmentSetResource,
} from "../../api/equipmentSetApi";

type Status = "idle" | "loading" | "succeeded" | "failed";

interface EquipmentSetState {
  deptRes: EquipmentSetDeptResRow[];
  status: Status;
  error: string | null;
  filterEquipmentSet: string;
  equipmentSetLov: string[];
  createHeaderOpen: boolean;
  editResourcesFor: string | null; // parent Equipment Set when Edit Resources is open
  resources: EquipmentSetResource[];
  resourceLov: string[];
  saving: boolean;
}

const initialState: EquipmentSetState = {
  deptRes: [],
  status: "idle",
  error: null,
  filterEquipmentSet: "",
  equipmentSetLov: [],
  createHeaderOpen: false,
  editResourcesFor: null,
  resources: [],
  resourceLov: [],
  saving: false,
};

export const loadDeptRes = createAsyncThunk(
  "equipmentSet/loadDeptRes",
  async (_: void, { getState }) => {
    const { equipmentSetBuilder } = getState() as RootState;
    const filter = equipmentSetBuilder.filterEquipmentSet;
    return getDeptRes(filter || undefined);
  },
);

export const loadEquipmentSetLov = createAsyncThunk("equipmentSet/loadLov", () => getEquipmentSetLov());

export const loadResources = createAsyncThunk(
  "equipmentSet/loadResources",
  (equipmentSet: string) => getResources(equipmentSet),
);

export const loadResourceLov = createAsyncThunk(
  "equipmentSet/loadResourceLov",
  (equipmentSet: string) => getResourceLov(equipmentSet),
);

export const addResourceThunk = createAsyncThunk(
  "equipmentSet/addResource",
  async ({ equipmentSet, resource1 }: { equipmentSet: string; resource1: string }, { dispatch }) => {
    await addResource(equipmentSet, resource1);
    await dispatch(loadResources(equipmentSet));
  },
);

export const updateResourceThunk = createAsyncThunk(
  "equipmentSet/updateResource",
  async (
    { esId, resource1, equipmentSet }: { esId: number; resource1: string; equipmentSet: string },
    { dispatch },
  ) => {
    await updateResource(esId, resource1);
    await dispatch(loadResources(equipmentSet));
  },
);

export const deleteResourceThunk = createAsyncThunk(
  "equipmentSet/deleteResource",
  async ({ esId, equipmentSet }: { esId: number; equipmentSet: string }, { dispatch }) => {
    await deleteResource(esId);
    await dispatch(loadResources(equipmentSet));
  },
);

export const createHeaderThunk = createAsyncThunk(
  "equipmentSet/createHeader",
  async (equipmentSet: string, { dispatch }) => {
    await createEquipmentSet(equipmentSet);
    await dispatch(loadEquipmentSetLov());
    await dispatch(loadDeptRes());
  },
);

const equipmentSetSlice = createSlice({
  name: "equipmentSetBuilder",
  initialState,
  reducers: {
    setFilterEquipmentSet(state, action: PayloadAction<string>) {
      state.filterEquipmentSet = action.payload;
    },
    openCreateHeader(state) {
      state.createHeaderOpen = true;
    },
    closeCreateHeader(state) {
      state.createHeaderOpen = false;
    },
    openEditResources(state, action: PayloadAction<string>) {
      state.editResourcesFor = action.payload;
      state.resources = [];
      state.resourceLov = [];
    },
    closeEditResources(state) {
      state.editResourcesFor = null;
      state.resources = [];
      state.resourceLov = [];
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(loadDeptRes.pending, (state) => {
        state.status = "loading";
        state.error = null;
      })
      .addCase(loadDeptRes.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.deptRes = action.payload;
      })
      .addCase(loadDeptRes.rejected, (state, action) => {
        state.status = "failed";
        state.error = action.error.message ?? "Load failed";
      })
      .addCase(loadEquipmentSetLov.fulfilled, (state, action) => {
        state.equipmentSetLov = action.payload;
      })
      .addCase(loadResources.fulfilled, (state, action) => {
        state.resources = action.payload;
      })
      .addCase(loadResourceLov.fulfilled, (state, action) => {
        state.resourceLov = action.payload;
      })
      .addCase(createHeaderThunk.pending, (state) => {
        state.saving = true;
      })
      .addCase(createHeaderThunk.fulfilled, (state) => {
        state.saving = false;
        state.createHeaderOpen = false;
      })
      .addCase(createHeaderThunk.rejected, (state, action) => {
        state.saving = false;
        state.error = action.error.message ?? "Create failed";
      });
  },
});

export const {
  setFilterEquipmentSet,
  openCreateHeader,
  closeCreateHeader,
  openEditResources,
  closeEditResources,
} = equipmentSetSlice.actions;
export default equipmentSetSlice.reducer;
