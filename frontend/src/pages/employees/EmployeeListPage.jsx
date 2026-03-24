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
import { useDeleteEmployee, useEmployees } from "../../hooks/useEmployees";

export default function EmployeeListPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [selectedId, setSelectedId] = useState(null);

  const { data, isLoading, error } = useEmployees({
    pageNumber,
    pageSize: 10,
  });

  const deleteMutation = useDeleteEmployee();

  const columns = useMemo(
    () => [
      {
        key: "firstName",
        header: "First Name",
      },
      {
        key: "lastName",
        header: "Last Name",
      },
      {
        key: "emailAddress",
        header: "Email",
      },
      {
        key: "age",
        header: "Age",
      },
      {
        key: "salary",
        header: "Salary",
      },
      {
        key: "departmentName",
        header: "Department",
        render: (row) =>
          row.departmentName || row.department?.departmentName || "-",
      },
      {
        key: "actions",
        header: "Actions",
        render: (row) => (
          <div className="action-buttons">
            <Link
              to={`/employees/${row.employeeId ?? row.id}/edit`}
              className="icon-link"
            >
              <Pencil size={16} />
            </Link>

            <button
              type="button"
              className="icon-btn danger-text"
              onClick={() => setSelectedId(row.employeeId ?? row.id)}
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
      toast.success("Employee deleted successfully");
      setSelectedId(null);
    } catch (err) {
      toast.error(err.message || "Delete failed");
    }
  }

  return (
    <div>
      <Breadcrumbs items={[{ label: "Employees" }]} />

      <PageHeader
        title="Employee List"
        description="Manage employee records"
        actions={
          <Link to="/employees/new" className="btn btn-primary">
            Add Employee
          </Link>
        }
      />

      {isLoading ? (
        <div className="page-card center-card">
          <LoadingSpinner />
        </div>
      ) : error ? (
        <div className="page-card">Failed to load employees.</div>
      ) : (
        <>
          <div className="page-card">
            <DataTable
              columns={columns}
              rows={data?.items || []}
              emptyState={
                <EmptyState
                  title="No employees found"
                  description="Create your first employee."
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
        title="Delete Employee"
        message="Are you sure you want to delete this employee?"
        onClose={() => setSelectedId(null)}
        onConfirm={handleDelete}
      />
    </div>
  );
}
