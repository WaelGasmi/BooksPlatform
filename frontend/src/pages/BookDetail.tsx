import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import { api } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { Bookmark } from "lucide-react";
import { toast } from "sonner";

export default function BookDetail() {
  const { id } = useParams();
  const [book, setBook] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    api(`/api/books/${id}`)
      .then((b) => setBook(b))
      .catch((e) => toast.error(e.message))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) {
    return (
      <div className="mx-auto max-w-4xl p-6">
        <Skeleton className="mb-4 h-6 w-48" />
        <div className="flex gap-6">
          <Skeleton className="h-64 w-40" />
          <div className="flex-1 space-y-2">
            <Skeleton className="h-8 w-2/3" />
            <Skeleton className="h-4 w-1/3" />
            <Skeleton className="h-4 w-full" />
            <Skeleton className="h-4 w-full" />
          </div>
        </div>
      </div>
    );
  }

  if (!book) return <div className="p-6">Book not found.</div>;

  return (
    <div className="mx-auto max-w-4xl p-6">
      {/* breadcrumbs */}
      <nav className="mb-4 text-sm text-muted-foreground">
        <Link to="/" className="hover:underline">Books</Link>
        <span className="mx-2">/</span>
        <span className="text-foreground">{book.title}</span>
      </nav>

      <Card className="flex flex-col gap-6 p-6 md:flex-row">
        <img
          src={book.posterUrl}
          alt={book.title}
          className="h-64 w-40 shrink-0 rounded object-cover shadow"
          onError={(e) => { (e.target as HTMLImageElement).style.display = "none"; }}
        />
        <div className="flex-1 space-y-2">
          <h1 className="text-2xl font-bold">{book.title}</h1>
          <p className="text-muted-foreground">by {(book.authors ?? []).join(", ")}</p>
          <div className="flex flex-wrap gap-1">
            {(book.genres ?? []).map((g: string) => (
              <span key={g} className="rounded bg-muted px-2 py-0.5 text-xs text-muted-foreground">{g}</span>
            ))}
          </div>
          <p className="text-sm text-muted-foreground">{book.description}</p>
          <div className="text-sm text-muted-foreground">{book.nbPages} pages · ${book.price} · ISBN {book.isbn}</div>
          <div className="text-sm text-muted-foreground">
            {[book.publicationYear, book.language, book.publisher].filter(Boolean).join(" · ") || "Additional details not available"}
          </div>
          <Button className="flex items-center gap-1">
            <Bookmark className="h-4 w-4" /> Want to Read
          </Button>
        </div>
      </Card>
    </div>
  );
}
