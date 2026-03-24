import { useNavigate, useParams } from "react-router";
import { toast } from "sonner";
import Breadcrumbs from "../../components/common/Breadcrumbs";
import LoadingSpinner from "../../components/common/LoadingSpinner";
import PageHeader from "../../components/common/PageHeader";
import DepartmentForm from "../../components/forms/DepartmentForm";
import { useDepartment, useUpdateDepartment } from "../../hooks/useDepartments";

export default function DepartmentEditPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { data, isLoading } = useDepartment(id);
  const updateMutation = useUpdateDepartment();

  async function handleSubmit(values) {
    try {
      await updateMutation.mutateAsync({ id, payload: values });
      toast.success("Department updated successfully");
      navigate("/departments");
    } catch (err) {
      toast.error(err.message || "Update failed");
    }
  }

  return (
    <div>
      <Breadcrumbs
        items={[
          { label: "Departments", to: "/departments" },
          { label: "Edit Department" },
        ]}
      />
      <PageHeader
        title="Edit Department"
        description="Update department details"
      />

      {isLoading ? (
        <div className="page-card center-card">
          <LoadingSpinner />
        </div>
      ) : (
        <DepartmentForm
          defaultValues={{
            departmentCode: data?.departmentCode || "",
            departmentName: data?.departmentName || "",
          }}
          onSubmit={handleSubmit}
          isSubmitting={updateMutation.isPending}
        />
      )}
    </div>
  );
}
