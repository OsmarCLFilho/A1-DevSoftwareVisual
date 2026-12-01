import { useState, useEffect } from "react";
import { Chamado } from "../models/chamado";

const base_url = "http://localhost:5000/api";

function ListaChamados() {
    const [chamados, setChamados] = useState<Chamado[]>([]);
    const [carregando, setCarregando] = useState<boolean>(true);

    useEffect(() => {
        fetch(`${base_url}/chamado/listar`)
            .then(resposta => resposta.json())
            .then(dados => {
                setChamados(dados);
                setCarregando(false);
            })
    }, []);

    const promote = (id: number) => {
        setCarregando(true)

        fetch(`${base_url}/chamado/alterar/${id}`,
            {
                method: "PATCH"
            }
        )
            .then(() =>
                fetch(`${base_url}/chamado/listar`))
            .then(resposta => resposta.json())
            .then(dados => {
                setChamados(dados);
                setCarregando(false);
            })
    }

    return (
        <div>
            <h2>Chamados</h2>

            {carregando && <p>Carregando chamados...</p>}

            {chamados.map(c => (
                <div key={c.id}>
                    <p>Id: {c.id}</p>
                    <p>Status: {c.status}</p>
                    <p>Descrição: {c.descricao}</p>
                    <button
                        type="button"
                        onClick={() => promote(c.id)}
                    >
                        Promover
                    </button>
                </div>
            ))}
        </div>
    );
}

export default ListaChamados;
