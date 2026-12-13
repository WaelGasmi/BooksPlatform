import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Search } from "lucide-react";

export default function Authors() {
  const [books, setBooks] = useState<any[]>([]);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api("/api/books").then((b) => setBooks(b ?? [])).finally(() => setLoading(false));
  }, []);

  const authors = Array.from(new Set(books.flatMap((b) => b.authors ?? []))).sort();
  const filtered = authors.filter((a) => a.toLowerCase().includes(search.toLowerCase()));

  if (loading) return <div className="p-8">Loading authors...</div>;

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="mx-auto max-w-6xl">
        <h1 className="mb-4 text-2xl font-bold text-foreground">Authors</h1>
        <div className="relative mb-4 max-w-md">
          <Search className="absolute left-2 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input placeholder="Search authors..." value={search} onChange={(e) => setSearch(e.target.value)} className="bg-card pl-8" />
        </div>
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          {filtered.map((a) => {
            const count = books.filter((b) => (b.authors ?? []).includes(a)).length;
            return (
              <Link key={a} to={`/authors/${encodeURIComponent(a)}`}>
                <Card className="bg-card p-4 hover:shadow-md transition">
                  <CardHeader className="p-0">
                    <CardTitle className="text-base">{a}</CardTitle>
                  </CardHeader>
                  <CardContent className="p-0 text-sm text-muted-foreground">
                    {count} book{count !== 1 ? "s" : ""}
                  </CardContent>
                </Card>
              </Link>
            );
          })}
        </div>
        {filtered.length === 0 && <p className="text-muted-foreground">No authors found.</p>}
      </div>
    </div>
  );
}
