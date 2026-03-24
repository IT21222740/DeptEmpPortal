import { useNavigate, useParams } from "react-router";
import { toast } from "sonner";
import Breadcrumbs from "../../components/common/Breadcrumbs";
import LoadingSpinner from "../../components/common/LoadingSpinner";
import PageHeader from "../../components/common/PageHeader";
import EmployeeForm from "../../components/forms/EmployeeForm";
import { useDepartmentOptions } from "../../hooks/useDepartments";
import { useEmployee, useUpdateEmployee } from "../../hooks/useEmployees";

export default function EmployeeEditPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { data: employee, isLoading: employeeLoading } = useEmployee(id);
  const { data: departments, isLoading: departmentsLoading } =
    useDepartmentOptions();
  const updateMutation = useUpdateEmployee();

  async function handleSubmit(values) {
    try {
      await updateMutation.mutateAsync({ id, payload: values });
      toast.success("Employee updated successfully");
      navigate("/employees");
    } catch (err) {
      toast.error(err.message || "Update failed");
    }
  }

  if (employeeLoading || departmentsLoading) {
    return (
      <div className="page-card center-card">
        <LoadingSpinner />
      </div>
    );
  }

  return (
    <div>
      <Breadcrumbs
        items={[
          { label: "Employees", to: "/employees" },
          { label: "Edit Employee" },
        ]}
      />
      <PageHeader title="Edit Employee" description="Update employee details" />

      <EmployeeForm
        defaultValues={{
          firstName: employee?.firstName || "",
          lastName: employee?.lastName || "",
          emailAddress: employee?.emailAddress || "",
          dateOfBirth: employee?.dateOfBirth
            ? employee.dateOfBirth.slice(0, 10)
            : "",
          salary: employee?.salary || "",
          departmentId: employee?.departmentId || "",
        }}
        departments={departments || []}
        onSubmit={handleSubmit}
        isSubmitting={updateMutation.isPending}
      />
    </div>
  );
}
