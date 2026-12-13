export default function Footer() {
  return (
    <footer className="border-t bg-background px-6 py-4 text-center text-xs text-muted-foreground">
      © {new Date().getFullYear()} BooksPlatform. All rights reserved.
    </footer>
  );
}
