import { Link } from "react-router";

export default function NotFoundPage() {
  return (
    <div className="page-card center-card">
      <h2>Page not found</h2>
      <p>The page you are looking for does not exist.</p>
      <Link to="/employees" className="btn btn-primary">
        Go to Employees
      </Link>
    </div>
  );
}
