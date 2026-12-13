import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "@/contexts/AuthContext";
import { useTheme } from "next-themes";
import { Button } from "@/components/ui/button";
import { Sun, Moon, BookOpen, User, LogOut } from "lucide-react";

export default function Header() {
  const { user, logout } = useAuth();
  const { theme, setTheme } = useTheme();
  const navigate = useNavigate();

  return (
    <header className="sticky top-0 z-50 border-b bg-background/95 backdrop-blur">
      <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-3">
        <div className="flex items-center gap-4">
          <Link to="/" className="flex items-center gap-2 text-lg font-bold">
            <BookOpen className="h-5 w-5" /> Books
          </Link>
          <Link to="/authors" className="text-sm hover:underline">Authors</Link>
          {user?.roles?.includes("Admin") && (
            <>
              <Link to="/admin" className="text-sm hover:underline">Dashboard</Link>
              <Link to="/users" className="text-sm hover:underline">Users</Link>
              <Link to="/admin/books/new" className="text-sm hover:underline">Add Book</Link>
            </>
          )}
        </div>
        <div className="flex items-center gap-2">
          <Button variant="ghost" size="icon" onClick={() => setTheme(theme === "dark" ? "light" : "dark")} aria-label="Toggle theme">
            {theme === "dark" ? <Sun className="h-4 w-4" /> : <Moon className="h-4 w-4" />}
          </Button>
          {user ? (
            <>
              <Button variant="ghost" size="sm" onClick={() => navigate("/profile")}>
                <User className="mr-1 h-4 w-4" /> Profile
              </Button>
              <Button variant="ghost" size="sm" onClick={() => { logout(); navigate("/"); }}>
                <LogOut className="mr-1 h-4 w-4" /> Logout
              </Button>
            </>
          ) : (
            <>
              <Button variant="ghost" size="sm" onClick={() => navigate("/login")}>Login</Button>
              <Button size="sm" onClick={() => navigate("/register")}>Register</Button>
            </>
          )}
        </div>
      </div>
    </header>
  );
}
