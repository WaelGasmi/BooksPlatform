import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "@/contexts/AuthContext";
import { api } from "@/lib/api";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import {
  BookOpen,
  Bookmark,
  BookPlus,
  CalendarDays,
  LayoutGrid,
  List as ListIcon,
  Search,
  SlidersHorizontal,
} from "lucide-react";

function Cover({ src, alt, className }: { src?: string; alt: string; className?: string }) {
  const [failed, setFailed] = useState(false);

  if (failed || !src) {
    return (
      <div className={`flex items-center justify-center bg-muted text-muted-foreground ${className ?? ""}`}>
        <BookOpen className="h-8 w-8 opacity-60" />
      </div>
    );
  }

  return <img src={src} alt={alt} className={className} onError={() => setFailed(true)} />;
}

export default function Books() {
  const { user } = useAuth();
  const [books, setBooks] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [genre, setGenre] = useState("");
  const [sort, setSort] = useState("title");
  const [view, setView] = useState<"grid" | "list">("grid");

  useEffect(() => {
    api("/api/books")
      .then((b) => setBooks(b ?? []))
      .catch(() => setBooks([]))
      .finally(() => setLoading(false));
  }, []);

  const genreCounts = useMemo(() => {
    const counts = new Map<string, number>();
    books.forEach((b) => (b.genres ?? []).forEach((g: string) => counts.set(g, (counts.get(g) ?? 0) + 1)));
    return counts;
  }, [books]);

  const genres = useMemo(() => Array.from(genreCounts.keys()).sort(), [genreCounts]);

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase();
    return books
      .filter((b) => {
        if (term && !b.title.toLowerCase().includes(term) && !(b.authors ?? []).join(" ").toLowerCase().includes(term)) return false;
        if (genre && !(b.genres ?? []).includes(genre)) return false;
        return true;
      })
      .sort((a, b) => {
        if (sort === "price") return a.price - b.price;
        if (sort === "pages") return (a.nbPages ?? 0) - (b.nbPages ?? 0);
        if (sort === "title") return a.title.localeCompare(b.title);
        return 0;
      });
  }, [books, search, genre, sort]);

  if (loading) {
    return (
      <div className="min-h-screen bg-background p-6">
        <div className="mx-auto max-w-6xl">
          <Skeleton className="mb-6 h-10 w-56 rounded-xl" />
          <div className="grid gap-x-5 gap-y-8 sm:grid-cols-2 lg:grid-cols-3">
            {Array.from({ length: 6 }).map((_, i) => (
              <div key={i} className="space-y-3">
                <Skeleton className="aspect-[2/3] w-full rounded-xl" />
                <Skeleton className="h-3 w-1/4" />
                <Skeleton className="h-4 w-4/5" />
                <Skeleton className="h-3 w-2/5" />
              </div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-background text-foreground">
      {/* toolbar */}
      <header className="border-b bg-card/80 backdrop-blur">
        <div className="mx-auto max-w-6xl px-6 py-5">
          <div className="flex flex-col gap-4 md:flex-row md:items-center">
            <div className="flex items-center gap-3">
              <div className="flex h-11 w-11 items-center justify-center rounded-2xl bg-primary/10 text-primary">
                <BookOpen className="h-5 w-5" />
              </div>
              <div>
                <h1 className="text-2xl font-semibold tracking-tight">Books</h1>
                <p className="text-sm text-muted-foreground">Browse the library and find your next read.</p>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-2 md:ml-auto">
              <div className="relative w-full sm:w-auto">
                <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
                <Input
                  placeholder="Search books or authors..."
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                  className="w-full pl-9 sm:w-60"
                />
              </div>

              <select
                aria-label="Sort books"
                value={sort}
                onChange={(e) => setSort(e.target.value)}
                className="h-8 rounded-lg border border-input bg-background px-3 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
              >
                <option value="title">Title</option>
                <option value="price">Price</option>
                <option value="pages">Pages</option>
              </select>

              <div className="flex items-center gap-0.5 rounded-lg border border-border bg-muted/50 p-0.5">
                <button
                  type="button"
                  onClick={() => setView("grid")}
                  className={`rounded-md p-1.5 transition-colors ${view === "grid" ? "bg-card text-foreground shadow-sm" : "text-muted-foreground hover:text-foreground"}`}
                  title="Grid view"
                  aria-label="Grid view"
                >
                  <LayoutGrid className="h-4 w-4" />
                </button>
                <button
                  type="button"
                  onClick={() => setView("list")}
                  className={`rounded-md p-1.5 transition-colors ${view === "list" ? "bg-card text-foreground shadow-sm" : "text-muted-foreground hover:text-foreground"}`}
                  title="List view"
                  aria-label="List view"
                >
                  <ListIcon className="h-4 w-4" />
                </button>
              </div>

              {user?.roles?.includes("Admin") && (
                <Link to="/admin/books/new">
                  <Button size="sm" className="gap-1.5 shadow-sm">
                    <BookPlus className="h-3.5 w-3.5" /> Add Book
                  </Button>
                </Link>
              )}
            </div>
          </div>
        </div>
      </header>

      <div className="mx-auto flex max-w-6xl flex-col gap-6 p-6 lg:flex-row">
        {/* genre filter */}
        <aside className="lg:w-52 lg:shrink-0">
          <div className="rounded-2xl border border-border bg-card p-4 shadow-sm lg:sticky lg:top-6">
            <div className="mb-3 flex items-center gap-2 text-sm font-medium">
              <SlidersHorizontal className="h-4 w-4 text-muted-foreground" />
              Genres
            </div>
            <div className="flex flex-wrap gap-2 lg:flex-col">
              <button
                type="button"
                onClick={() => setGenre("")}
                className={`flex items-center justify-between gap-2 rounded-full px-3 py-1.5 text-xs font-medium transition-colors lg:w-full ${
                  genre === ""
                    ? "bg-primary text-primary-foreground shadow-sm"
                    : "bg-secondary text-secondary-foreground hover:bg-accent"
                }`}
              >
                All Genres
                <span className={`rounded-full px-1.5 text-[10px] ${genre === "" ? "bg-primary-foreground/20" : "bg-background/60"}`}>
                  {books.length}
                </span>
              </button>
              {genres.map((g) => (
                <button
                  key={g}
                  type="button"
                  onClick={() => setGenre(g)}
                  className={`flex items-center justify-between gap-2 rounded-full px-3 py-1.5 text-xs font-medium transition-colors lg:w-full ${
                    genre === g
                      ? "bg-primary text-primary-foreground shadow-sm"
                      : "bg-secondary text-secondary-foreground hover:bg-accent"
                  }`}
                >
                  {g}
                  <span className={`rounded-full px-1.5 text-[10px] ${genre === g ? "bg-primary-foreground/20" : "bg-background/60"}`}>
                    {genreCounts.get(g)}
                  </span>
                </button>
              ))}
            </div>
          </div>
        </aside>

        <main className="min-w-0 flex-1">
          <div className="mb-4 flex items-center justify-between gap-3">
            <p className="text-sm text-muted-foreground">
              <span className="font-semibold text-foreground">{filtered.length}</span> {filtered.length === 1 ? "book" : "books"}
            </p>
            {genre && (
              <Button type="button" variant="ghost" size="xs" onClick={() => setGenre("")}>
                Clear filter
              </Button>
            )}
          </div>

          {filtered.length === 0 ? (
            <div className="rounded-2xl border border-dashed border-border bg-card p-12 text-center">
              <BookOpen className="mx-auto mb-3 h-8 w-8 text-muted-foreground" />
              <p className="font-medium">No books found</p>
              <p className="mt-1 text-sm text-muted-foreground">Try a different search or genre.</p>
            </div>
          ) : view === "grid" ? (
            <div className="grid gap-x-5 gap-y-8 sm:grid-cols-2 lg:grid-cols-3">
              {filtered.map((b) => (
                <article key={b.id} className="group flex flex-col gap-3">
                  <div className="relative">
                    <Link
                      to={`/books/${b.id}`}
                      className="relative block aspect-[2/3] overflow-hidden rounded-xl bg-muted shadow-sm ring-1 ring-foreground/5 transition-all duration-300 group-hover:-translate-y-1 group-hover:shadow-xl group-hover:ring-primary/30"
                    >
                      <Cover
                        src={b.posterUrl}
                        alt={b.title}
                        className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.04]"
                      />
                      <div className="absolute inset-0 bg-gradient-to-t from-foreground/60 via-transparent to-transparent opacity-0 transition-opacity duration-300 group-hover:opacity-100" />
                      <span className="absolute inset-x-3 bottom-3 translate-y-2 rounded-lg bg-background/95 py-1.5 text-center text-xs font-medium text-foreground opacity-0 shadow-sm backdrop-blur transition-all duration-300 group-hover:translate-y-0 group-hover:opacity-100">
                        View details
                      </span>
                    </Link>
                    <Button
                      type="button"
                      variant="secondary"
                      size="icon"
                      className="absolute right-2 top-2 z-10 h-8 w-8 rounded-full bg-background/90 text-foreground shadow-sm opacity-100 backdrop-blur transition-opacity sm:opacity-0 sm:group-hover:opacity-100 focus-visible:opacity-100"
                      title="Want to Read"
                    >
                      <Bookmark className="h-3.5 w-3.5" />
                    </Button>
                  </div>

                  <div className="px-0.5">
                    <p className="mb-1 text-[10px] font-semibold uppercase tracking-[0.14em] text-primary">
                      {b.genres?.[0] ?? "Book"}
                    </p>
                    <div className="flex items-start justify-between gap-2">
                      <h3 className="line-clamp-2 text-[15px] font-semibold leading-snug tracking-tight">
                        <Link to={`/books/${b.id}`} className="transition-colors hover:text-primary">{b.title}</Link>
                      </h3>
                      <span className="shrink-0 rounded-full bg-primary/10 px-2 py-0.5 text-xs font-semibold text-primary">
                        ${b.price}
                      </span>
                    </div>
                    <p className="mt-1 line-clamp-1 text-xs text-muted-foreground">by {(b.authors ?? []).join(", ")}</p>
                    <div className="mt-2 flex flex-wrap items-center gap-x-3 gap-y-1 text-[11px] text-muted-foreground">
                      <span className="flex items-center gap-1">
                        <BookOpen className="h-3 w-3" /> {b.nbPages ?? 0} pages
                      </span>
                      {b.publicationYear && (
                        <span className="flex items-center gap-1">
                          <CalendarDays className="h-3 w-3" /> {b.publicationYear}
                        </span>
                      )}
                    </div>
                  </div>
                </article>
              ))}
            </div>
          ) : (
            <div className="flex flex-col gap-3">
              {filtered.map((b) => (
                <article
                  key={b.id}
                  className="group flex flex-col gap-4 rounded-2xl border border-border bg-card p-4 shadow-sm transition-all hover:border-primary/40 hover:shadow-md sm:flex-row"
                >
                  <Link to={`/books/${b.id}`} className="h-40 w-full shrink-0 overflow-hidden rounded-xl bg-muted sm:h-28 sm:w-20">
                    <Cover
                      src={b.posterUrl}
                      alt={b.title}
                      className="h-full w-full object-cover transition-transform duration-300 group-hover:scale-105"
                    />
                  </Link>

                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-start justify-between gap-2">
                      <div className="min-w-0">
                        <h3 className="truncate font-semibold tracking-tight">
                          <Link to={`/books/${b.id}`} className="hover:text-primary">{b.title}</Link>
                        </h3>
                        <p className="text-sm text-muted-foreground">by {(b.authors ?? []).join(", ")}</p>
                      </div>
                      <span className="rounded-full bg-primary/10 px-2.5 py-1 text-sm font-semibold text-primary">
                        ${b.price}
                      </span>
                    </div>

                    <div className="mt-2 flex flex-wrap gap-1.5">
                      {(b.genres ?? []).map((g: string) => (
                        <span key={g} className="rounded-full bg-accent px-2 py-0.5 text-[11px] font-medium text-accent-foreground">
                          {g}
                        </span>
                      ))}
                    </div>

                    <p className="mt-2 line-clamp-2 text-sm text-muted-foreground">{b.description}</p>

                    <div className="mt-3 flex flex-wrap items-center gap-4 text-xs text-muted-foreground">
                      <span className="flex items-center gap-1">
                        <BookOpen className="h-3.5 w-3.5" /> {b.nbPages ?? 0} pages
                      </span>
                      {b.publicationYear && (
                        <span className="flex items-center gap-1">
                          <CalendarDays className="h-3.5 w-3.5" /> {b.publicationYear}
                        </span>
                      )}
                      {b.language && <span>{b.language}</span>}
                    </div>
                  </div>

                  <div className="flex shrink-0 items-end justify-end sm:w-28">
                    <Button type="button" variant="secondary" size="sm" className="gap-1.5">
                      <Bookmark className="h-3.5 w-3.5" /> Want to Read
                    </Button>
                  </div>
                </article>
              ))}
            </div>
          )}
        </main>
      </div>
    </div>
  );
}
