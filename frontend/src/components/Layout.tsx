import { Outlet } from "react-router-dom";
import TopNav from "./TopNav";

// App shell: top tab bar + routed page content below.
export default function Layout() {
  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <TopNav />
      <main className="p-8">
        <Outlet />
      </main>
    </div>
  );
}
