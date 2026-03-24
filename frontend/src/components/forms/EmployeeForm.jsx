import { useMemo } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { employeeSchema } from "../../schemas/employeeSchema";
import { calcAge } from "../../utils/calcAge";
import Button from "../common/Button";
import FormField from "../common/FormField";
import Input from "../common/Input";
import Select from "../common/Select";

export default function EmployeeForm({
  defaultValues,
  departments,
  onSubmit,
  isSubmitting,
}) {
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(employeeSchema),
    defaultValues: defaultValues || {
      firstName: "",
      lastName: "",
      emailAddress: "",
      dateOfBirth: "",
      salary: "",
      departmentId: "",
    },
  });

  const dateOfBirth = watch("dateOfBirth");
  const age = useMemo(() => calcAge(dateOfBirth), [dateOfBirth]);

  return (
    <form className="page-card form-grid" onSubmit={handleSubmit(onSubmit)}>
      <FormField label="First Name" error={errors.firstName?.message}>
        <Input {...register("firstName")} error={errors.firstName?.message} />
      </FormField>

      <FormField label="Last Name" error={errors.lastName?.message}>
        <Input {...register("lastName")} error={errors.lastName?.message} />
      </FormField>

      <FormField label="Email" error={errors.emailAddress?.message}>
        <Input
          type="email"
          {...register("emailAddress")}
          error={errors.emailAddress?.message}
        />
      </FormField>

      <FormField label="Date of Birth" error={errors.dateOfBirth?.message}>
        <Input
          type="date"
          {...register("dateOfBirth")}
          error={errors.dateOfBirth?.message}
        />
      </FormField>

      <FormField label="Age">
        <Input value={age || ""} readOnly />
      </FormField>

      <FormField label="Salary" error={errors.salary?.message}>
        <Input
          type="number"
          step="0.01"
          {...register("salary")}
          error={errors.salary?.message}
        />
      </FormField>

      <FormField label="Department" error={errors.departmentId?.message}>
        <Select
          {...register("departmentId")}
          error={errors.departmentId?.message}
        >
          <option value="">Select department</option>
          {departments?.map((dept) => (
            <option
              key={dept.departmentId ?? dept.id}
              value={dept.departmentId ?? dept.id}
            >
              {dept.departmentName}
            </option>
          ))}
        </Select>
      </FormField>

      <div className="form-actions">
        <Button type="submit" disabled={isSubmitting}>
          Save
        </Button>
      </div>
    </form>
  );
}
