import { useEffect, useState } from "react";
import { useAuth } from "@/contexts/AuthContext";
import { api } from "@/lib/api";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Search, UserCog } from "lucide-react";
import { toast } from "sonner";

const ROLES = ["Reader", "Author", "Admin"];

export default function Users() {
  const { user } = useAuth();
  const [users, setUsers] = useState<any[]>([]);
  const [roles, setRoles] = useState<Record<number, string>>({});
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [busyId, setBusyId] = useState<number | null>(null);

  const isAdmin = user?.roles?.includes("Admin");

  async function load() {
    try {
      const u = await api("/api/users");
      setUsers(u ?? []);
      const initial: Record<number, string> = {};
      (u ?? []).forEach((x: any) => { initial[x.id] = x.role ?? "Reader"; });
      setRoles(initial);
    } catch (e: any) {
      setError(e.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    if (isAdmin) load();
    else setLoading(false);
  }, [isAdmin]);

  async function promote(id: number, email: string) {
    setBusyId(id);
    setError("");
    try {
      await api("/api/auth/promote", {
        method: "POST",
        body: JSON.stringify({ email, role: roles[id] }),
      });
      toast.success(`${email} is now ${roles[id]}`);
      await load();
    } catch (e: any) {
      setError(e.message || "Promotion failed");
    } finally {
      setBusyId(null);
    }
  }

  if (!user) return <div className="p-8">Please log in.</div>;
  if (!isAdmin) return <div className="p-8 text-destructive">Admin only.</div>;
  if (loading) return <div className="p-8">Loading users...</div>;

  const filtered = users.filter((u) =>
    `${u.firstName} ${u.lastName} ${u.email}`.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="mx-auto max-w-6xl">
        <h1 className="mb-4 text-2xl font-bold text-foreground">Users</h1>
        {error && <p className="mb-2 text-sm text-destructive">{error}</p>}
        <div className="relative mb-4 max-w-md">
          <Search className="absolute left-2 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input placeholder="Search users..." value={search} onChange={(e) => setSearch(e.target.value)} className="bg-card pl-8" />
        </div>
        <div className="overflow-x-auto rounded border bg-card">
          <table className="w-full text-sm">
            <thead className="bg-muted text-left">
              <tr>
                <th className="p-2">ID</th>
                <th className="p-2">Name</th>
                <th className="p-2">Email</th>
                <th className="p-2">Current role</th>
                <th className="p-2">Change role</th>
              </tr>
            </thead>
            <tbody>
              {filtered.map((u) => (
                <tr key={u.id} className="border-t">
                  <td className="p-2">{u.id}</td>
                  <td className="p-2">{u.firstName} {u.lastName}</td>
                  <td className="p-2">{u.email}</td>
                  <td className="p-2"><span className="rounded bg-muted px-2 py-0.5 text-xs">{u.role}</span></td>
                  <td className="p-2">
                    <div className="flex items-center gap-2">
                      <select
                        value={roles[u.id] ?? u.role ?? "Reader"}
                        onChange={(e) => setRoles((r) => ({ ...r, [u.id]: e.target.value }))}
                        className="rounded border border-border bg-card px-2 py-1 text-sm"
                      >
                        {ROLES.map((r) => <option key={r} value={r}>{r}</option>)}
                      </select>
                      <Button
                        size="sm"
                        variant="outline"
                        disabled={busyId === u.id || roles[u.id] === u.role}
                        onClick={() => promote(u.id, u.email)}
                        className="flex items-center gap-1"
                      >
                        <UserCog className="h-3 w-3" />
                        {busyId === u.id ? "Saving..." : "Apply"}
                      </Button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        {filtered.length === 0 && <p className="mt-2 text-muted-foreground">No users found.</p>}
      </div>
    </div>
  );
}
