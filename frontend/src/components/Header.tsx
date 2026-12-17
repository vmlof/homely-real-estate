export default function Header({ title, subtitle }: HeaderProps) {
  return (
    <header className="mb-7">
      <h1 className="text-xl font-semibold">{title}</h1>
      <p className="text-muted-foreground mt-2 text-sm">{subtitle}</p>
    </header>
  );
}
