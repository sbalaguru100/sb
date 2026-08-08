interface PagePlaceholderProps {
  title: string;
  description?: string;
}

// Shared shell for the module pages that don't have real content yet.
export default function PagePlaceholder({ title, description }: PagePlaceholderProps) {
  return (
    <section>
      <h2 className="text-2xl font-semibold tracking-tight">{title}</h2>
      <p className="mt-2 text-slate-500">
        {description ?? "This module is not implemented yet."}
      </p>
      <div className="mt-6 rounded-lg border border-dashed border-slate-300 bg-white p-10 text-center text-slate-400">
        Coming soon
      </div>
    </section>
  );
}
