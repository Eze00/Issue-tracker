import { NavLink } from 'react-router-dom';

export function Navbar() {
  return (
    <header className="navbar">
      <span className="navbar-title">Issue Tracker</span>
      <nav className="navbar-links">
        <NavLink to="/" end>
          All Issues
        </NavLink>
        <NavLink to="/issues/new">Create Issue</NavLink>
      </nav>
    </header>
  );
}
