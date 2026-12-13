import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { LayoutDashboard, Users, BookOpen, ShieldCheck, UserCheck, PenLine, BookPlus } from "lucide-react";

export default function AdminDashboard() {
  const [users, setUsers] = useState<any[]>([]);
  const [books, setBooks] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([api("/api/users"), api("/api/books")])
      .then(([u, b]) => { setUsers(u ?? []); setBooks(b ?? []); })
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="p-8">Loading dashboard...</div>;
  if (error) return <div className="p-8 text-destructive">{error}</div>;

  const countRole = (role: string) => users.filter((u) => u.role === role).length;
  const recentBooks = [...books].sort((a, b) => b.id - a.id).slice(0, 5);
  const recentUsers = [...users].sort((a, b) => b.id - a.id).slice(0, 5);

  const stats = [
    { label: "Users", value: users.length, icon: Users, link: "/users" },
    { label: "Books", value: books.length, icon: BookOpen, link: "/books" },
    { label: "Admins", value: countRole("Admin"), icon: ShieldCheck, link: "/users" },
    { label: "Authors", value: countRole("Author"), icon: PenLine, link: "/users" },
    { label: "Readers", value: countRole("Reader"), icon: UserCheck, link: "/users" },
  ];

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="mx-auto max-w-6xl space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="flex items-center gap-2 text-2xl font-bold text-foreground">
            <LayoutDashboard className="h-6 w-6" /> Admin dashboard
          </h1>
          <Link to="/admin/books/new">
            <Button className="flex items-center gap-1"><BookPlus className="h-4 w-4" /> Add book</Button>
          </Link>
        </div>

        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-5">
          {stats.map((s) => (
            <Link key={s.label} to={s.link}>
              <Card className="bg-card shadow-sm hover:shadow-md">
                <CardHeader className="pb-1">
                  <CardTitle className="flex items-center gap-2 text-sm text-muted-foreground">
                    <s.icon className="h-4 w-4" /> {s.label}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-2xl font-bold text-foreground">{s.value}</CardContent>
              </Card>
            </Link>
          ))}
        </div>

        <div className="grid gap-4 lg:grid-cols-2">
          <Card className="bg-card shadow-sm">
            <CardHeader><CardTitle>Recent books</CardTitle></CardHeader>
            <CardContent className="space-y-2 text-sm">
              {recentBooks.map((b) => (
                <Link key={b.id} to={`/books/${b.id}`} className="flex justify-between hover:underline">
                  <span>{b.title}</span><span className="text-muted-foreground">#{b.id}</span>
                </Link>
              ))}
              {recentBooks.length === 0 && <p className="text-muted-foreground">No books yet.</p>}
            </CardContent>
          </Card>

          <Card className="bg-card shadow-sm">
            <CardHeader><CardTitle>Recent users</CardTitle></CardHeader>
            <CardContent className="space-y-2 text-sm">
              {recentUsers.map((u) => (
                <div key={u.id} className="flex justify-between">
                  <span>{u.firstName} {u.lastName}</span>
                  <span className="text-muted-foreground">{u.email} · {u.role}</span>
                </div>
              ))}
              {recentUsers.length === 0 && <p className="text-muted-foreground">No users yet.</p>}
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
