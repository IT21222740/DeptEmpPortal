import { z } from "zod";

export const employeeSchema = z.object({
  firstName: z.string().trim().min(1, "First name is required"),
  lastName: z.string().trim().min(1, "Last name is required"),
  emailAddress: z
    .string()
    .trim()
    .min(1, "Email is required")
    .email("Invalid email"),
  dateOfBirth: z.string().min(1, "Date of birth is required"),
  salary: z.coerce.number().positive("Salary must be greater than 0"),
  departmentId: z.string().min(1, "Department is required"),
});
