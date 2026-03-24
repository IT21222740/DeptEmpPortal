import { Menu } from "lucide-react";

export default function Topbar({ onMenuClick }) {
  return (
    <header className="topbar">
      <button className="icon-btn menu-btn" onClick={onMenuClick}>
        <Menu size={20} />
      </button>
      <h1 className="topbar-title">Department Employee Portal</h1>
    </header>
  );
}
