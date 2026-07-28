import { createAsyncThunk, createSlice } from "@reduxjs/toolkit";
import { apiClient } from "../../api/client";

export interface HealthResponse {
  status: string;
  service: string;
}

type Status = "idle" | "loading" | "succeeded" | "failed";

interface HealthState {
  status: Status;
  data: HealthResponse | null;
  error: string | null;
}

const initialState: HealthState = {
  status: "idle",
  data: null,
  error: null,
};

// Calls the backend liveness endpoint — proves the API + Redux + Axios wiring.
export const fetchHealth = createAsyncThunk("health/fetch", async () => {
  const response = await apiClient.get<HealthResponse>("/api/health");
  return response.data;
});

const healthSlice = createSlice({
  name: "health",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchHealth.pending, (state) => {
        state.status = "loading";
        state.error = null;
      })
      .addCase(fetchHealth.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.data = action.payload;
      })
      .addCase(fetchHealth.rejected, (state, action) => {
        state.status = "failed";
        state.error = action.error.message ?? "Request failed";
      });
  },
});

export default healthSlice.reducer;
