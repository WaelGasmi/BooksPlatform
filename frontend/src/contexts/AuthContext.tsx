import { createContext, useContext, useState, type ReactNode } from "react";
import { getToken, setToken, clearToken, decodeJwt, api } from "@/lib/api";

const AuthContext = createContext<any>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<any>(() => {
    const t = getToken();
    if (!t) return null;
    const p = decodeJwt(t);
    return p ? { email: p.email, roles: p.roles ?? [], userId: p.userId ? Number(p.userId) : null } : null;
  });

  async function login(email: string, password: string) {
    const res = await api("/api/auth/login", { method: "POST", body: JSON.stringify({ email, password }) });
    setToken(res.token);
    const p = decodeJwt(res.token);
    setUser({ email: p.email, roles: p.roles ?? [], userId: p.userId ? Number(p.userId) : null });
  }

  async function register(data: any) {
    const res = await api("/api/auth/register", { method: "POST", body: JSON.stringify(data) });
    setToken(res.token);
    const p = decodeJwt(res.token);
    setUser({ email: p.email, roles: p.roles ?? [], userId: p.userId ? Number(p.userId) : null });
  }

  function logout() { clearToken(); setUser(null); }

  return (
    <AuthContext.Provider value={{ user, login, register, logout, isAdmin: user?.roles?.includes("Admin") }}>
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => useContext(AuthContext);
