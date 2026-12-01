import { useState, SubmitEvent } from "react";

const base_url = "http://localhost:5000/api";

function CadastroChamado() {
    const [desc, setDesc] = useState<string>('');

    const onSubmit = (e: SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();

        const chamado = {
            descricao: desc
        };

        fetch(`${base_url}/chamado/cadastrar`,
            {
                method: "POST",
                headers: {'Content-Type': "application/json"},
                body: JSON.stringify(chamado)
            }
        );
    }

    return (
        <div>
            <h2>Chamados</h2>

            <form onSubmit={onSubmit}>
                <label>Descrição</label>
                <textarea
                    required
                    value={desc}
                    onChange={(e) => setDesc(e.target.value)}
                />
                <button type="submit">Salvar</button>
            </form>
        </div>
    )
}

export default CadastroChamado;
