import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/contexts/AuthContext";
import { api } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { toast } from "sonner";

export default function Profile() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [profile, setProfile] = useState<any>(null);
  const [editing, setEditing] = useState(false);
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!user?.userId) return;
    api(`/api/users/${user.userId}`)
      .then((p: any) => { setProfile(p); setFirstName(p.firstName); setLastName(p.lastName); setEmail(p.email); })
      .catch((e: any) => toast.error(e.message));
  }, [user]);

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!user?.userId) return;
    setLoading(true);
    try {
      const updated: any = await api(`/api/users/${user.userId}`, {
        method: "PUT",
        body: JSON.stringify({ firstName, lastName, email, role: profile?.role }),
      });
      setProfile(updated);
      setEditing(false);
      toast.success("Profile updated");
    } catch (err: any) {
      toast.error(err.message || "Update failed");
    } finally {
      setLoading(false);
    }
  }

  function handleLogout() { logout(); navigate("/login"); }

  if (!user) return <div className="flex min-h-screen items-center justify-center"><p>Not logged in. <a href="/login" className="underline">Login</a></p></div>;

  return (
    <div className="flex min-h-screen items-center justify-center bg-background p-4">
      <Card className="w-full max-w-md bg-card text-foreground">
        <CardHeader>
          <CardTitle>Profile</CardTitle>
          <CardDescription>{user.email} {user.roles?.includes("Admin") && "(Admin)"}</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          {!editing ? (
            <>
              <div><p className="text-sm text-muted-foreground">First name</p><p className="font-medium">{profile?.firstName}</p></div>
              <div><p className="text-sm text-muted-foreground">Last name</p><p className="font-medium">{profile?.lastName}</p></div>
              <div><p className="text-sm text-muted-foreground">Email</p><p className="font-medium">{profile?.email}</p></div>
              <div><p className="text-sm text-muted-foreground">Role</p><p className="font-medium">{profile?.role}</p></div>
              <div><p className="text-sm text-muted-foreground">User ID</p><p className="font-medium">{user.userId}</p></div>
            </>
          ) : (
            <form onSubmit={handleSave} className="space-y-4">
              <div className="space-y-2"><Label htmlFor="firstName">First name</Label><Input id="firstName" value={firstName} onChange={(e) => setFirstName(e.target.value)} required /></div>
              <div className="space-y-2"><Label htmlFor="lastName">Last name</Label><Input id="lastName" value={lastName} onChange={(e) => setLastName(e.target.value)} required /></div>
              <div className="space-y-2"><Label htmlFor="email">Email</Label><Input id="email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required /></div>
              <Button type="submit" disabled={loading}>{loading ? "Saving..." : "Save"}</Button>
            </form>
          )}
        </CardContent>
        <CardFooter className="flex gap-2">
          {!editing && <Button variant="outline" onClick={() => setEditing(true)}>Edit</Button>}
          {editing && <Button variant="ghost" onClick={() => setEditing(false)}>Cancel</Button>}
          <Button variant="destructive" onClick={handleLogout}>Logout</Button>
        </CardFooter>
      </Card>
    </div>
  );
}
