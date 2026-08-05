import { apiClient } from "./client";

export interface ResourceScheduleFilters {
  region?: string;
  departmentClass?: string;
  resource?: string;
  org?: string;
  equipmentSet?: string;
}

export interface ResourceScheduleRow {
  toolSchedId: number;
  rowIdentifier: string | null;
  startDate: string | null;
  endDate: string | null;
  resourceName: string | null;
  uom: string | null;
  equipmentSet: string | null;
  daysRequired: number | null;
  daysAvailable: number | null;
  duration: number | null;
  demandQuantity: number | null;
  supplyQuantity: number | null;
  unmentDemand: number | null;
}

const base = "/api/resource-scheduling";

export async function getResourceSchedules(filters: ResourceScheduleFilters): Promise<ResourceScheduleRow[]> {
  const { data } = await apiClient.get<ResourceScheduleRow[]>(base, {
    params: {
      region: filters.region || undefined,
      departmentClass: filters.departmentClass || undefined,
      resource: filters.resource || undefined,
      org: filters.org || undefined,
      equipmentSet: filters.equipmentSet || undefined,
    },
  });
  return data;
}

export async function getResourceSchedulingLov(endpoint: string): Promise<string[]> {
  const { data } = await apiClient.get<string[]>(`${base}/lovs/${endpoint}`);
  return data;
}

export async function updateScheduleDates(
  toolSchedId: number,
  startDate: string,
  endDate: string,
): Promise<void> {
  await apiClient.put(`${base}/${toolSchedId}/dates`, {
    startDate,
    endDate,
  });
}
