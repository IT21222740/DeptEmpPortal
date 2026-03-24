import { useNavigate } from "react-router";
import { toast } from "sonner";
import Breadcrumbs from "../../components/common/Breadcrumbs";
import PageHeader from "../../components/common/PageHeader";
import DepartmentForm from "../../components/forms/DepartmentForm";
import { useCreateDepartment } from "../../hooks/useDepartments";

export default function DepartmentCreatePage() {
  const navigate = useNavigate();
  const createMutation = useCreateDepartment();

  async function handleSubmit(values) {
    try {
      await createMutation.mutateAsync(values);
      toast.success("Department created successfully");
      navigate("/departments");
    } catch (err) {
      toast.error(err.message || "Create failed");
    }
  }

  return (
    <div>
      <Breadcrumbs
        items={[
          { label: "Departments", to: "/departments" },
          { label: "Add Department" },
        ]}
      />
      <PageHeader
        title="Add Department"
        description="Create a new department"
      />
      <DepartmentForm
        onSubmit={handleSubmit}
        isSubmitting={createMutation.isPending}
      />
    </div>
  );
}
