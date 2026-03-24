import { useNavigate } from "react-router";
import { toast } from "sonner";
import Breadcrumbs from "../../components/common/Breadcrumbs";
import LoadingSpinner from "../../components/common/LoadingSpinner";
import PageHeader from "../../components/common/PageHeader";
import EmployeeForm from "../../components/forms/EmployeeForm";
import { useDepartmentOptions } from "../../hooks/useDepartments";
import { useCreateEmployee } from "../../hooks/useEmployees";

export default function EmployeeCreatePage() {
  const navigate = useNavigate();
  const createMutation = useCreateEmployee();
  const { data: departments, isLoading } = useDepartmentOptions();

  async function handleSubmit(values) {
    try {
      await createMutation.mutateAsync(values);
      toast.success("Employee created successfully");
      navigate("/employees");
    } catch (err) {
      toast.error(err.message || "Create failed");
    }
  }

  return (
    <div>
      <Breadcrumbs
        items={[
          { label: "Employees", to: "/employees" },
          { label: "Add Employee" },
        ]}
      />
      <PageHeader title="Add Employee" description="Create a new employee" />
      {isLoading ? (
        <div className="page-card center-card">
          <LoadingSpinner />
        </div>
      ) : (
        <EmployeeForm
          departments={departments || []}
          onSubmit={handleSubmit}
          isSubmitting={createMutation.isPending}
        />
      )}
    </div>
  );
}
