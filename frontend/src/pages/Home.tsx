import { useEffect } from "react";
import { useAppDispatch, useAppSelector } from "../app/hooks";
import { fetchHealth } from "../features/health/healthSlice";

// Landing page. Also fetches API health to prove the API -> Redux -> UI wiring.
export default function Home() {
  const dispatch = useAppDispatch();
  const { status, data, error } = useAppSelector((state) => state.health);

  useEffect(() => {
    dispatch(fetchHealth());
  }, [dispatch]);

  return (
    <section>
      <h2 className="text-2xl font-semibold tracking-tight">Home</h2>
      <p className="mt-2 text-slate-500">
        Welcome to the ADS Planning dashboard. Select a module from the tabs above.
      </p>

      <div className="mt-6 rounded-lg border border-slate-200 bg-white p-5">
        <h3 className="text-sm font-semibold text-slate-700">Backend API status</h3>
        {status === "loading" && <p className="mt-1 text-slate-500">Checking…</p>}
        {status === "succeeded" && data && (
          <p className="mt-1 text-emerald-600">
            {data.status} — {data.service}
          </p>
        )}
        {status === "failed" && (
          <p className="mt-1 text-red-600">Unavailable{error ? `: ${error}` : ""}</p>
        )}
      </div>
    </section>
  );
}
