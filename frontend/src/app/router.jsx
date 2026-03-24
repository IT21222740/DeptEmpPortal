import { createBrowserRouter, Navigate } from "react-router";
import AppLayout from "../components/layout/AppLayout";
import HomeRedirect from "../pages/HomeRedirect";
import NotFoundPage from "../pages/NotFoundPage";
import EmployeeListPage from "../pages/employees/EmployeeListPage";
import EmployeeCreatePage from "../pages/employees/EmployeeCreatePage";
import EmployeeEditPage from "../pages/employees/EmployeeEditPage";
import DepartmentListPage from "../pages/departments/DepartmentListPage";
import DepartmentCreatePage from "../pages/departments/DepartmentCreatePage";
import DepartmentEditPage from "../pages/departments/DepartmentEditPage";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <AppLayout />,
    children: [
      { index: true, element: <HomeRedirect /> },
      { path: "employees", element: <EmployeeListPage /> },
      { path: "employees/new", element: <EmployeeCreatePage /> },
      { path: "employees/:id/edit", element: <EmployeeEditPage /> },
      { path: "departments", element: <DepartmentListPage /> },
      { path: "departments/new", element: <DepartmentCreatePage /> },
      { path: "departments/:id/edit", element: <DepartmentEditPage /> },
      { path: "*", element: <NotFoundPage /> },
    ],
  },
]);
