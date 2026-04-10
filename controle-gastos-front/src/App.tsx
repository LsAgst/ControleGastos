import "./App.css";
import Categorias from "./pages/categorias";
import Dashboard from "./pages/Dashboard";
import Pessoas from "./pages/Pessoas";
import Transacoes from "./pages/Transacoes";

function App() {
  return (
    <main className="app-shell">
      <header>
        <h1>Controle de Gastos</h1>
      </header>

      <Dashboard />
      <Pessoas />
      <Categorias />
      <Transacoes />
    </main>
  );
}

export default App;