import { Route, Routes } from 'react-router-dom';
import { Navbar } from './components/Navbar';
import { CreateIssue } from './pages/CreateIssue';
import { EditIssue } from './pages/EditIssue';
import { Home } from './pages/Home';
import './App.css';

function App() {
  return (
    <>
      <Navbar />
      <main className="page-content">
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/issues/new" element={<CreateIssue />} />
          <Route path="/issues/:id/edit" element={<EditIssue />} />
        </Routes>
      </main>
    </>
  );
}

export default App;
