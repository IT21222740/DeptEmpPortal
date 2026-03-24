import { apiClient } from "./client";

export async function getDepartments({ pageNumber = 1, pageSize = 10 }) {
  const result = await apiClient.get(
    `/departments?pageNumber=${pageNumber}&pageSize=${pageSize}&IsActive=true`,
  );
  return result.data;
}

export async function getDepartmentById(id) {
  const result = await apiClient.get(`/departments/${id}`);
  return result.data;
}

export async function createDepartment(payload) {
  const result = await apiClient.post("/departments", payload);
  return result.data;
}

export async function updateDepartment(id, payload) {
  const result = await apiClient.put(`/departments/${id}`, payload);
  return result.data;
}

export async function deleteDepartment(id) {
  const result = await apiClient.delete(`/departments/${id}`);
  return result.data;
}

export async function getDepartmentOptions() {
  const result = await apiClient.get(
    "/departments?pageNumber=1&pageSize=1000&IsActive=true",
  );
  return result.data.items;
}
