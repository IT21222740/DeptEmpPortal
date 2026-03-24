import { apiClient } from "./client";

export async function getEmployees({ pageNumber = 1, pageSize = 10 }) {
  const result = await apiClient.get(
    `/employees?pageNumber=${pageNumber}&pageSize=${pageSize}&IsActive=true`,
  );
  return result.data;
}

export async function getEmployeeById(id) {
  const result = await apiClient.get(`/employees/${id}`);
  return result.data;
}

export async function createEmployee(payload) {
  const result = await apiClient.post("/employees", payload);
  return result.data;
}

export async function updateEmployee(id, payload) {
  const result = await apiClient.put(`/employees/${id}`, payload);
  return result.data;
}

export async function deleteEmployee(id) {
  const result = await apiClient.delete(`/employees/${id}`);
  return result.data;
}
