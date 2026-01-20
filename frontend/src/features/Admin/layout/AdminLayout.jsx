import '../styles/admin.css';

const AdminLayout = ({ sidebar, header, children }) => (
  <div className="super-admin-shell">
    <aside className="super-admin-shell__sidebar">{sidebar}</aside>
    <section className="super-admin-shell__body">
      <header className="super-admin-shell__header">{header}</header>
      <main className="super-admin-shell__main">{children}</main>
    </section>
  </div>
);

export default AdminLayout;
