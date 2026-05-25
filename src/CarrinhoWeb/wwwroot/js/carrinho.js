// carrinho.js — integração com CarrinhoApi.
// Fluxos: carregarCarrinho, adicionarItem, removerItem, atualizarQuantidade.
// A URL base da API vem do servidor em window.__apiBase (renderizado pelo Razor).

(function () {
    'use strict';

    const apiBase = (window.__apiBase || '').replace(/\/$/, '');
    const endpoint = (path) => `${apiBase}${path}`;

    const $tbody = document.getElementById('tbody-itens');
    const $linhaVazia = document.getElementById('linha-vazia');
    const $totalItens = document.getElementById('total-itens');
    const $valorTotal = document.getElementById('valor-total');
    const $alerta = document.getElementById('alerta');
    const $form = document.getElementById('form-adicionar-item');
    const $modalEl = document.getElementById('modalAdicionarItem');
    const modal = bootstrap.Modal.getOrCreateInstance($modalEl);

    const formatadorBRL = new Intl.NumberFormat('pt-BR', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
    });

    // -- Render -----------------------------------------------------------

    function renderCarrinho(carrinho) {
        $tbody.innerHTML = '';
        if (!carrinho.itens || carrinho.itens.length === 0) {
            $linhaVazia.classList.remove('d-none');
        } else {
            $linhaVazia.classList.add('d-none');
            for (const item of carrinho.itens) {
                $tbody.appendChild(criarLinha(item));
            }
        }
        $totalItens.textContent = String(carrinho.totalItens ?? 0);
        $valorTotal.textContent = formatadorBRL.format(carrinho.valorTotal ?? 0);
    }

    function criarLinha(item) {
        const tr = document.createElement('tr');
        tr.dataset.id = String(item.id);
        tr.innerHTML = `
            <td class="nome-produto"></td>
            <td>
                <input type="number" class="form-control form-control-sm input-quantidade"
                       min="1" step="1" value="${item.quantidade}" aria-label="Quantidade" />
            </td>
            <td class="text-end preco-unitario"></td>
            <td class="text-end preco-total"></td>
            <td class="text-end">
                <button type="button" class="btn btn-sm btn-outline-danger btn-excluir" aria-label="Excluir">
                    Excluir
                </button>
            </td>`;
        tr.querySelector('.nome-produto').textContent = item.nomeProduto;
        tr.querySelector('.preco-unitario').textContent = `R$ ${formatadorBRL.format(item.precoUnitario)}`;
        tr.querySelector('.preco-total').textContent = `R$ ${formatadorBRL.format(item.precoTotal)}`;

        const $qtd = tr.querySelector('.input-quantidade');
        $qtd.addEventListener('input', () => agendarAtualizacao(tr, $qtd));

        tr.querySelector('.btn-excluir').addEventListener('click', () => removerItem(tr));
        return tr;
    }

    // -- Erros ------------------------------------------------------------

    function mostrarErro(mensagem) {
        $alerta.textContent = mensagem;
        $alerta.classList.remove('d-none');
        clearTimeout(mostrarErro._t);
        mostrarErro._t = setTimeout(esconderErro, 4500);
    }

    function esconderErro() {
        $alerta.classList.add('d-none');
    }

    async function extrairMensagem(response) {
        try {
            const corpo = await response.json();
            return corpo?.mensagem || `Erro HTTP ${response.status}`;
        } catch {
            return `Erro HTTP ${response.status}`;
        }
    }

    // -- API calls --------------------------------------------------------

    async function carregarCarrinho() {
        try {
            const r = await fetch(endpoint('/api/carrinho'), { headers: { Accept: 'application/json' } });
            if (!r.ok) {
                mostrarErro(await extrairMensagem(r));
                return;
            }
            renderCarrinho(await r.json());
        } catch (e) {
            mostrarErro(`Falha ao carregar carrinho: ${e.message}`);
        }
    }

    async function adicionarItem(payload) {
        const r = await fetch(endpoint('/api/carrinho'), {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
            body: JSON.stringify(payload),
        });
        if (!r.ok) {
            mostrarErro(await extrairMensagem(r));
            return false;
        }
        await carregarCarrinho();
        return true;
    }

    async function removerItem(tr) {
        const id = tr.dataset.id;
        const r = await fetch(endpoint(`/api/carrinho/${id}`), { method: 'DELETE' });
        if (!r.ok) {
            mostrarErro(await extrairMensagem(r));
            return;
        }
        await carregarCarrinho();
    }

    async function atualizarQuantidade(tr, quantidade) {
        const id = tr.dataset.id;
        const r = await fetch(endpoint(`/api/carrinho/${id}`), {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
            body: JSON.stringify({ quantidade }),
        });
        if (!r.ok) {
            mostrarErro(await extrairMensagem(r));
            await carregarCarrinho(); // re-sincroniza após falha
            return;
        }
        const body = await r.json();
        // Atualização cirúrgica da linha + totais (mais responsivo que reload total)
        tr.querySelector('.preco-total').textContent = `R$ ${formatadorBRL.format(body.item.precoTotal)}`;
        await recomputarTotaisLocais();
    }

    // -- Debounce no PUT --------------------------------------------------

    function agendarAtualizacao(tr, $input) {
        clearTimeout(tr._t);
        tr._t = setTimeout(() => {
            const valor = parseInt($input.value, 10);
            if (!Number.isFinite(valor) || valor < 1) {
                mostrarErro('Quantidade deve ser ≥ 1.');
                return;
            }
            atualizarQuantidade(tr, valor);
        }, 400);
    }

    async function recomputarTotaisLocais() {
        // Re-fetch para garantir consistência com o servidor (totais derivados).
        const r = await fetch(endpoint('/api/carrinho'));
        if (!r.ok) return;
        const carrinho = await r.json();
        $totalItens.textContent = String(carrinho.totalItens ?? 0);
        $valorTotal.textContent = formatadorBRL.format(carrinho.valorTotal ?? 0);
    }

    // -- Modal: submit ---------------------------------------------------

    $form.addEventListener('submit', async (ev) => {
        ev.preventDefault();
        ev.stopPropagation();

        if (!$form.checkValidity()) {
            $form.classList.add('was-validated');
            return;
        }

        const payload = {
            nomeProduto: document.getElementById('input-nome-produto').value.trim(),
            precoUnitario: parseFloat(document.getElementById('input-preco-unitario').value),
            quantidade: parseInt(document.getElementById('input-quantidade').value, 10),
        };

        const ok = await adicionarItem(payload);
        if (ok) {
            modal.hide();
            $form.reset();
            $form.classList.remove('was-validated');
            document.getElementById('input-quantidade').value = '1';
        }
    });

    $modalEl.addEventListener('hidden.bs.modal', () => {
        $form.classList.remove('was-validated');
    });

    // -- Bootstrap --------------------------------------------------------

    document.addEventListener('DOMContentLoaded', carregarCarrinho);
})();
