import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { Toaster } from "@/components/ui/sonner";
import { AuthProvider, useAuth } from "@/contexts/AuthContext";
import Layout from "@/components/Layout";
import Login from "@/pages/Login";
import Register from "@/pages/Register";
import Profile from "@/pages/Profile";
import Books from "@/pages/Books";
import BookDetail from "@/pages/BookDetail";
import Authors from "@/pages/Authors";
import AuthorDetail from "@/pages/AuthorDetail";
import Users from "@/pages/Users";
import AddBook from "@/pages/AddBook";
import AdminDashboard from "@/pages/AdminDashboard";

function Protected({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  return <>{children}</>;
}

function AdminOnly({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (!user.roles?.includes("Admin")) return <Navigate to="/" replace />;
  return <>{children}</>;
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/" element={<Layout><Books /></Layout>} />
          <Route path="/books" element={<Layout><Books /></Layout>} />
          <Route path="/books/:id" element={<Layout><BookDetail /></Layout>} />
          <Route path="/authors" element={<Layout><Authors /></Layout>} />
          <Route path="/authors/:name" element={<Layout><AuthorDetail /></Layout>} />
          <Route path="/admin" element={<Layout><AdminOnly><AdminDashboard /></AdminOnly></Layout>} />
          <Route path="/users" element={<Layout><AdminOnly><Users /></AdminOnly></Layout>} />
          <Route path="/admin/books/new" element={<Layout><AdminOnly><AddBook /></AdminOnly></Layout>} />
          <Route path="/profile" element={<Layout><Protected><Profile /></Protected></Layout>} />
        </Routes>
        <Toaster position="top-right" />
      </BrowserRouter>
    </AuthProvider>
  );
}
