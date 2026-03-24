import { ChevronRight } from "lucide-react";
import { Link } from "react-router";

export default function Breadcrumbs({ items }) {
  return (
    <div className="breadcrumbs">
      {items.map((item, index) => (
        <div className="breadcrumb-item" key={item.label}>
          {item.to ? (
            <Link to={item.to}>{item.label}</Link>
          ) : (
            <span>{item.label}</span>
          )}
          {index < items.length - 1 ? <ChevronRight size={14} /> : null}
        </div>
      ))}
    </div>
  );
}
