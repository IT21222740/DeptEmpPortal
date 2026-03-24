import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { departmentSchema } from "../../schemas/departmentSchema";
import Button from "../common/Button";
import FormField from "../common/FormField";
import Input from "../common/Input";

export default function DepartmentForm({
  defaultValues,
  onSubmit,
  isSubmitting,
}) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(departmentSchema),
    defaultValues: defaultValues || {
      departmentCode: "",
      departmentName: "",
    },
  });

  return (
    <form className="page-card form-grid" onSubmit={handleSubmit(onSubmit)}>
      <FormField label="Department Code" error={errors.departmentCode?.message}>
        <Input
          {...register("departmentCode")}
          error={errors.departmentCode?.message}
        />
      </FormField>

      <FormField label="Department Name" error={errors.departmentName?.message}>
        <Input
          {...register("departmentName")}
          error={errors.departmentName?.message}
        />
      </FormField>

      <div className="form-actions">
        <Button type="submit" disabled={isSubmitting}>
          Save
        </Button>
      </div>
    </form>
  );
}
