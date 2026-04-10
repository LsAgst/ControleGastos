import { useEffect, useState } from "react";
import { api, getApiErrorMessage } from "../services/api";
import { Pessoa } from "../types/Pessoa";

function Pessoas() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState(0);
  const [loading, setLoading] = useState(false);

  const carregarPessoas = async () => {
    setLoading(true);
    try {
      const response = await api.get<Pessoa[]>("/Pessoa");
      setPessoas(response.data);
    } catch (error) {
      alert(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    carregarPessoas();
  }, []);

  const criarPessoa = async () => {
    const nomeTratado = nome.trim();

    // Valida antes de enviar.
    if (!nomeTratado) {
      alert("Nome e obrigatorio");
      return;
    }

    if (nomeTratado.length > 200) {
      alert("Nome deve ter no maximo 200 caracteres");
      return;
    }

    if (idade < 0) {
      alert("Idade invalida");
      return;
    }

    try {
      await api.post("/Pessoa", { nome: nomeTratado, idade });

      setNome("");
      setIdade(0);

      // Atualiza a lista.
      carregarPessoas();
    } catch (error) {
      alert(getApiErrorMessage(error));
    }
  };


  return (
    <section className="card">
      <h2>Pessoas</h2>

      <input
        placeholder="Nome"
        value={nome}
        onChange={(e) => setNome(e.target.value)}
      />

      <input
        type="number"
        placeholder="Idade"
        min={0}
        value={idade}
        onChange={(e) => setIdade(Number(e.target.value))}
      />

      <button onClick={criarPessoa}>Cadastrar</button>

      {loading && <p>Carregando pessoas...</p>}

      <ul>
        {pessoas.map((p) => (
          <li key={p.id}>
            {p.nome} - {p.idade} anos
          </li>
        ))}
      </ul>
    </section>
  );
}

export default Pessoas;