import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import { api } from "@/lib/api";
import { Card } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Bookmark } from "lucide-react";

export default function AuthorDetail() {
  const { name } = useParams();
  const authorName = decodeURIComponent(name ?? "");
  const [books, setBooks] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api("/api/books")
      .then((b) => setBooks((b ?? []).filter((x: any) => (x.authors ?? []).includes(authorName))))
      .finally(() => setLoading(false));
  }, [authorName]);

  if (loading) return <div className="p-8">Loading...</div>;

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="mx-auto max-w-6xl">
        <nav className="mb-4 text-sm text-muted-foreground">
          <Link to="/authors" className="hover:underline">Authors</Link>
          <span className="mx-2">/</span>
          <span className="text-foreground">{authorName}</span>
        </nav>
        <h1 className="mb-4 text-2xl font-bold text-foreground">{authorName}</h1>
        <p className="mb-4 text-muted-foreground">{books.length} book{books.length !== 1 ? "s" : ""}</p>
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {books.map((b) => (
            <Card key={b.id} className="flex flex-col border-border bg-card p-4 shadow-sm">
              <img src={b.posterUrl} alt={b.title} className="mb-2 h-48 w-full rounded object-cover shadow" onError={(e) => { (e.target as HTMLImageElement).style.display = "none"; }} />
              <h3 className="text-base font-semibold text-foreground">{b.title}</h3>
              <div className="mt-2 flex items-center justify-between">
                <span className="text-sm text-muted-foreground">{b.nbPages} pages · ${b.price}</span>
                <Button size="sm" className="flex items-center gap-1"><Bookmark className="h-3 w-3" /> Want to Read</Button>
              </div>
            </Card>
          ))}
        </div>
      </div>
    </div>
  );
}
