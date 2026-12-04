# Loja, inventário e cuidados — implementação inicial
04/12/2026. Código e gerador de cena atualizados na main; não executados no Unity.

## Arte e catálogo
ItemPresentation associa 59 dos 60 IDs aos arquivos existentes, incluindo os 12 trajes. Cupcake é o único alimento sem imagem correspondente identificada pelo inventário de nomes; permanece no catálogo lógico e oculto na loja visual até receber arte. Não usar sprite de outro alimento como substituto. Conferir aparência e transparência no Editor. 

## Interface
UnityItemPanel reutiliza seis cartões por página, filtros Todos/Alimentos/Bebidas/Higiene/Brinquedos/Roupas, saldo, preços, quantidade, benefícios, feedback PT-BR e paginação. Loja compra uma unidade por toque, moeda determinada pelo catálogo, desabilita duplicata de item único. Inventário mostra itens possuídos; no banheiro, sala e guarda-roupa abre com filtro contextual. Cozinha permite alimentos e bebidas. A aparência original pode ser restaurada no guarda-roupa. Prévia de roupa é imagem do cartão, não provador animado.
O gerador PandinhaSceneBuilder monta os dois modais e botões do lobby, liga referências reais, callbacks e bloqueio de controles de fundo. Cores e fonte provisórias da identidade já definida. As ações são verificadas por tela e cômodo, usando EconomyService ou WardrobeService; preço e benefícios não são aceitos como parâmetros da UI. O núcleo ainda admite chamadas diretas fora do cômodo; a restrição é da interface atual.
A cada sucesso tenta salvar, informa falhas de gravação sem repetir a transação. Limita toques repetidos no mesmo painel a 0,35s. Não há garantia de transação online. Sem pagamentos reais.

## Cuidados
Cozinha: alimentar/beber; banheiro: usar higiene; sala: brincar; guarda-roupa: equipar/despir. Consumo, XP e missões usam regras existentes. Sem animações de comer, sequência de banho/escovação, arrastar itens, confirmação de compra, quantidade múltipla ou provador completo nesta versão. Não apresentar esses recursos como concluídos.

## Validação
ItemPresentationSmoke verifica IDs, 59 caminhos distintos, ausência de cupcake e regra de cômodo. CI .NET não compila scripts Unity. Menu Pandinha X > Montar cena inicial gera os painéis numa Boot.unity nova; não sobrescreve cena existente. Caso já tenha criado uma, preservar a anterior antes de gerar outra. Testar filtros, paginação, compras, saldo, estoque, roupa, estado de sono, modal, layout e save em Play Mode e Android. SuperDB permanece sem alterações.
