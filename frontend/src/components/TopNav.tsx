import { NavLink } from "react-router-dom";

// Single source of truth for the dashboard navigation.
export const navItems = [
  { label: "Home", to: "/" },
  { label: "Equipment Set Definition", to: "/equipment-set-definition" },
  { label: "Resource Scheduling", to: "/resource-scheduling" },
  { label: "Equipment Scheduling", to: "/equipment-scheduling" },
  { label: "Idle Tools", to: "/idle-tools" },
  { label: "SKU CA", to: "/sku-ca" },
];

export default function TopNav() {
  return (
    <header className="bg-slate-900 text-slate-100">
      <div className="px-6 pt-4">
        <h1 className="text-lg font-semibold tracking-tight">ADS Planning</h1>
        <p className="text-xs text-slate-400">Dashboard</p>
      </div>
      <nav className="flex flex-wrap gap-1 px-4 pt-3">
        {navItems.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            end={item.to === "/"}
            className={({ isActive }) =>
              [
                "rounded-t-md px-4 py-2 text-sm font-medium transition-colors border-b-2",
                isActive
                  ? "bg-slate-50 text-slate-900 border-indigo-600"
                  : "text-slate-300 border-transparent hover:bg-slate-800 hover:text-white",
              ].join(" ")
            }
          >
            {item.label}
          </NavLink>
        ))}
      </nav>
    </header>
  );
}
