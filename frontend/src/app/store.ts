import { configureStore } from "@reduxjs/toolkit";
import healthReducer from "../features/health/healthSlice";
import equipmentReducer from "../features/equipment/equipmentSlice";
import equipmentSetBuilderReducer from "../features/equipmentSet/equipmentSetSlice";

export const store = configureStore({
  reducer: {
    health: healthReducer,
    equipment: equipmentReducer,
    equipmentSetBuilder: equipmentSetBuilderReducer,
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
