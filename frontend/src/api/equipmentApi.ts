import { apiClient } from "./client";

// ---- Types (mirror the backend contracts) ---------------------------------------------------

export interface EquipmentSetRow {
  emId: number;
  plant: string | null;
  productLine: string | null;
  departmentClass: string | null;
  resource1: string | null;
  equipment: string | null;
  equipmentSet: string | null;
  equipmentStatus: string | null;
  expectedReturnDate: string | null;
  notes: string | null;
  equipment2: string | null;
  other1: string | null;
  other2: string | null;
  other3: string | null;
  other4: string | null;
  maintenanceStartDate: string | null;
  maintenanceEndDate: string | null;
  maintenanceOrg: string | null;
}

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface EquipmentSearchFilters {
  plant?: string;
  equipmentSet?: string;
  departmentClass?: string;
  resource?: string;
  headEquipment?: string;
  moldEquipment?: string;
  equipmentStatus?: string;
}

// Editable fields written to XXADS_PLAN_EQUIP_MASTER.
export interface EquipmentMasterInput {
  equipmentSet: string | null;
  equipmentStatus: string | null;
  equipment: string | null; // Head Equipment
  equipment2: string | null; // Mold Equipment
  other1: string | null;
  other2: string | null;
  other3: string | null;
  other4: string | null;
  notes: string | null;
  maintenanceOrg: string | null;
  maintenanceStartDate: string | null;
  maintenanceEndDate: string | null;
}

// ---- API calls ------------------------------------------------------------------------------

export async function searchEquipmentSets(
  filters: EquipmentSearchFilters,
  page: number,
  pageSize: number,
): Promise<PagedResult<EquipmentSetRow>> {
  const params = { ...filters, page, pageSize };
  const { data } = await apiClient.get<PagedResult<EquipmentSetRow>>("/api/equipment-sets", { params });
  return data;
}

export async function getEquipmentSet(emId: number): Promise<EquipmentSetRow> {
  const { data } = await apiClient.get<EquipmentSetRow>(`/api/equipment-sets/${emId}`);
  return data;
}

export async function createEquipmentMaster(input: EquipmentMasterInput): Promise<number> {
  const { data } = await apiClient.post<{ emId: number }>("/api/equipment-master", input);
  return data.emId;
}

export async function updateEquipmentMaster(emId: number, input: EquipmentMasterInput): Promise<void> {
  await apiClient.put(`/api/equipment-master/${emId}`, input);
}

// ---- LOV calls ------------------------------------------------------------------------------

const lov = (path: string, params?: Record<string, string>) =>
  apiClient.get<string[]>(`/api/equipment-sets/lovs/${path}`, { params }).then((r) => r.data);

export const getPlants = () => lov("plants");
export const getDepartmentClasses = (plant?: string) =>
  lov("department-classes", plant ? { plant } : undefined);
export const getResources = () => lov("resources");
export const getEquipmentSetsLov = () => lov("equipment-sets");
export const getHeadEquipment = () => lov("head-equipment");
export const getMoldEquipment = () => lov("mold-equipment");

export const EQUIPMENT_STATUS_OPTIONS = ["ON", "OFF"] as const;
