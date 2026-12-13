import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/contexts/AuthContext";
import { api } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { BookPlus } from "lucide-react";
import { toast } from "sonner";

const DEFAULT_GENRES = ["Fantasy", "Fiction", "Mystery", "Romance", "Sci-Fi", "Thriller"];
const CURRENT_YEAR = new Date().getFullYear();
const YEARS = Array.from({ length: CURRENT_YEAR - 1899 }, (_, i) => CURRENT_YEAR - i);

export default function AddBook() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [coverFile, setCoverFile] = useState<File | null>(null);
  const [coverUrl, setCoverUrl] = useState("");
  const [availableGenres, setAvailableGenres] = useState<string[]>(DEFAULT_GENRES);
  const [selectedGenres, setSelectedGenres] = useState<string[]>([]);
  const [form, setForm] = useState({
    title: "",
    authors: "",
    isbn: "",
    description: "",
    price: "0",
    nbPages: "0",
    publicationYear: "",
    language: "",
    publisher: "",
  });

  useEffect(() => {
    api("/api/books")
      .then((books: any[]) => {
        const foundGenres = Array.from(new Set((books ?? []).flatMap((b) => b.genres ?? []))).sort() as string[];
        if (foundGenres.length) setAvailableGenres(foundGenres);
      })
      .catch(() => {});
  }, []);

  if (!user?.roles?.includes("Admin")) {
    return <div className="p-8 text-destructive">Admin only.</div>;
  }

  function set(field: string, value: string) {
    setForm((f) => ({ ...f, [field]: value }));
    setError("");
  }

  function toggleGenre(genre: string) {
    setSelectedGenres((current) =>
      current.includes(genre) ? current.filter((g) => g !== genre) : [...current, genre]
    );
    setError("");
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError("");
    if (!form.title.trim() || !form.authors.trim() || !form.isbn.trim() || !form.description.trim() || selectedGenres.length === 0 || !coverFile) {
      setError("Title, authors, at least one genre, ISBN, description and a cover image are required.");
      return;
    }

    setLoading(true);
    try {
      const data = new FormData();
      data.append("file", coverFile);
      const uploaded = await api("/api/books/cover", { method: "POST", body: data });

      await api("/api/books", {
        method: "POST",
        body: JSON.stringify({
          title: form.title.trim(),
          authors: form.authors.split(",").map((a) => a.trim()).filter(Boolean),
          genres: selectedGenres,
          isbn: form.isbn.trim(),
          description: form.description.trim(),
          posterUrl: uploaded.url,
          price: Number(form.price) || 0,
          nbPages: Number(form.nbPages) || 0,
          publicationYear: form.publicationYear ? Number(form.publicationYear) : null,
          language: form.language.trim() || null,
          publisher: form.publisher.trim() || null,
        }),
      });
      toast.success("Book added");
      navigate("/books");
    } catch (err: any) {
      setError(err.message || "Could not add book");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="mx-auto max-w-2xl">
        <Card className="bg-card shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <BookPlus className="h-5 w-5" /> Add a book
            </CardTitle>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit} className="space-y-4">
              {error && <p className="text-sm text-destructive">{error}</p>}

              <div className="space-y-2">
                <Label htmlFor="title">Title</Label>
                <Input id="title" value={form.title} onChange={(e) => set("title", e.target.value)} required className={error ? "border-destructive" : ""} />
              </div>

              <div className="space-y-2">
                <Label htmlFor="authors">Authors (comma separated)</Label>
                <Input id="authors" value={form.authors} onChange={(e) => set("authors", e.target.value)} required />
              </div>

              <div className="space-y-2">
                <Label>Genres</Label>
                <div className="grid grid-cols-2 gap-2 sm:grid-cols-3">
                  {availableGenres.map((g) => (
                    <label key={g} className="flex items-center gap-2 text-sm">
                      <input
                        type="checkbox"
                        checked={selectedGenres.includes(g)}
                        onChange={() => toggleGenre(g)}
                        className="h-4 w-4"
                      />
                      {g}
                    </label>
                  ))}
                </div>
              </div>

              <div className="grid gap-4 sm:grid-cols-3">
                <div className="space-y-2">
                  <Label htmlFor="isbn">ISBN</Label>
                  <Input id="isbn" value={form.isbn} onChange={(e) => set("isbn", e.target.value)} required />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="price">Price ($)</Label>
                  <Input id="price" type="number" min="0" step="0.01" value={form.price} onChange={(e) => set("price", e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="nbPages">Pages</Label>
                  <Input id="nbPages" type="number" min="0" value={form.nbPages} onChange={(e) => set("nbPages", e.target.value)} />
                </div>
              </div>

              <div className="grid gap-4 sm:grid-cols-3">
                <div className="space-y-2">
                  <Label htmlFor="publicationYear">Publication year</Label>
                  <select
                    id="publicationYear"
                    value={form.publicationYear}
                    onChange={(e) => set("publicationYear", e.target.value)}
                    className="w-full rounded-md border border-border bg-card px-3 py-2 text-sm"
                  >
                    <option value="">Unknown</option>
                    {YEARS.map((y) => <option key={y} value={y}>{y}</option>)}
                  </select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="language">Language</Label>
                  <Input id="language" value={form.language} onChange={(e) => set("language", e.target.value)} placeholder="English" />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="publisher">Publisher</Label>
                  <Input id="publisher" value={form.publisher} onChange={(e) => set("publisher", e.target.value)} />
                </div>
              </div>

              <div className="space-y-2">
                <Label htmlFor="cover">Cover image (jpg, png, webp, gif — max 5 MB)</Label>
                <Input
                  id="cover"
                  type="file"
                  accept="image/jpeg,image/png,image/webp,image/gif"
                  onChange={(e) => {
                    setCoverFile(e.target.files?.[0] ?? null);
                    setCoverUrl("");
                    setError("");
                  }}
                  required
                />
                {coverUrl && <img src={coverUrl} alt="Cover preview" className="h-32 rounded object-cover shadow" />}
              </div>

              <div className="space-y-2">
                <Label htmlFor="description">Description</Label>
                <textarea
                  id="description"
                  value={form.description}
                  onChange={(e) => set("description", e.target.value)}
                  rows={4}
                  required
                  className="w-full rounded-md border border-border bg-card p-2 text-sm"
                />
              </div>

              <div className="flex gap-2">
                <Button type="submit" disabled={loading} className="flex items-center gap-2">
                  <BookPlus className="h-4 w-4" /> {loading ? "Adding..." : "Add book"}
                </Button>
                <Button type="button" variant="outline" onClick={() => navigate("/books")}>Cancel</Button>
              </div>
            </form>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
