import { useMemo, useState } from "react";
import { Link } from "react-router";
import { Pencil, Trash2 } from "lucide-react";
import { toast } from "sonner";

import Breadcrumbs from "../../components/common/Breadcrumbs";
import ConfirmDialog from "../../components/common/ConfirmDialog";
import EmptyState from "../../components/common/EmptyState";
import LoadingSpinner from "../../components/common/LoadingSpinner";
import PageHeader from "../../components/common/PageHeader";
import Pagination from "../../components/common/Pagination";
import DataTable from "../../components/data/DataTable";
import {
  useDeleteDepartment,
  useDepartments,
} from "../../hooks/useDepartments";

export default function DepartmentListPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [selectedId, setSelectedId] = useState(null);

  const { data, isLoading, error } = useDepartments({
    pageNumber,
    pageSize: 10,
  });

  const deleteMutation = useDeleteDepartment();

  const columns = useMemo(
    () => [
      {
        key: "departmentCode",
        header: "Code",
      },
      {
        key: "departmentName",
        header: "Department Name",
      },
      {
        key: "actions",
        header: "Actions",
        render: (row) => (
          <div className="action-buttons">
            <Link
              to={`/departments/${row.departmentId ?? row.id}/edit`}
              className="icon-link"
            >
              <Pencil size={16} />
            </Link>

            <button
              type="button"
              className="icon-btn danger-text"
              onClick={() => setSelectedId(row.departmentId ?? row.id)}
            >
              <Trash2 size={16} />
            </button>
          </div>
        ),
      },
    ],
    [],
  );

  async function handleDelete() {
    try {
      await deleteMutation.mutateAsync(selectedId);
      toast.success("Department deleted successfully");
      setSelectedId(null);
    } catch (err) {
      toast.error(err.message || "Delete failed");
    }
  }

  return (
    <div>
      <Breadcrumbs items={[{ label: "Departments" }]} />

      <PageHeader
        title="Department List"
        description="Manage department records"
        actions={
          <Link to="/departments/new" className="btn btn-primary">
            Add Department
          </Link>
        }
      />

      {isLoading ? (
        <div className="page-card center-card">
          <LoadingSpinner />
        </div>
      ) : error ? (
        <div className="page-card">Failed to load departments.</div>
      ) : (
        <>
          <div className="page-card">
            <DataTable
              columns={columns}
              rows={data?.items || []}
              emptyState={
                <EmptyState
                  title="No departments found"
                  description="Create your first department."
                />
              }
            />
          </div>

          <Pagination
            pageNumber={data?.pageNumber || 1}
            totalPages={data?.totalPages || 0}
            onPageChange={setPageNumber}
          />
        </>
      )}

      <ConfirmDialog
        open={!!selectedId}
        title="Delete Department"
        message="Are you sure you want to delete this department?"
        onClose={() => setSelectedId(null)}
        onConfirm={handleDelete}
      />
    </div>
  );
}
