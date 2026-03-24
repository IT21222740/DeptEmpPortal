import { z } from "zod";

export const departmentSchema = z.object({
  departmentCode: z
    .string()
    .trim()
    .min(1, "Department code is required")
    .max(20, "Max 20 characters"),
  departmentName: z
    .string()
    .trim()
    .min(1, "Department name is required")
    .max(100, "Max 100 characters"),
});
