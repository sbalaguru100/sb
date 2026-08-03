import { apiClient } from "./client";

export interface EquipmentSetDeptResRow {
  equipmentSet: string | null;
  departmentClass: string | null;
  resourceCode: string | null;
}

export interface EquipmentSetResource {
  esId: number;
  equipmentSet: string | null;
  resource1: string | null;
}

const base = "/api/equipment-set";

export async function getDeptRes(equipmentSet?: string): Promise<EquipmentSetDeptResRow[]> {
  const { data } = await apiClient.get<EquipmentSetDeptResRow[]>(`${base}/dept-res`, {
    params: equipmentSet ? { equipmentSet } : undefined,
  });
  return data;
}

export async function getEquipmentSetLov(): Promise<string[]> {
  const { data } = await apiClient.get<string[]>(`${base}/dept-res/lovs/equipment-sets`);
  return data;
}

export async function getResources(equipmentSet: string): Promise<EquipmentSetResource[]> {
  const { data } = await apiClient.get<EquipmentSetResource[]>(`${base}/resources`, {
    params: { equipmentSet },
  });
  return data;
}

export async function getResourceLov(equipmentSet: string): Promise<string[]> {
  const { data } = await apiClient.get<string[]>(`${base}/resource-lov`, {
    params: { equipmentSet },
  });
  return data;
}

export async function addResource(equipmentSet: string, resource1: string): Promise<number> {
  const { data } = await apiClient.post<{ esId: number }>(`${base}/resources`, {
    equipmentSet,
    resource1,
  });
  return data.esId;
}

export async function updateResource(esId: number, resource1: string): Promise<void> {
  await apiClient.put(`${base}/resources/${esId}`, { resource1 });
}

export async function deleteResource(esId: number): Promise<void> {
  await apiClient.delete(`${base}/resources/${esId}`);
}

export async function createEquipmentSet(equipmentSet: string): Promise<number> {
  const { data } = await apiClient.post<{ esId: number }>(base, { equipmentSet });
  return data.esId;
}
