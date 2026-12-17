# Capturas do Homely

Use este roteiro para atualizar as capturas do [README principal](../../README.md). Mantenha os arquivos nesta pasta com os nomes abaixo para preservar os links da capa e das galerias.

## Antes de capturar

1. Rode o Homely com um banco de testes e o Mailpit. Use John e Carol em janelas independentes. Nunca exponha credenciais, notificações pessoais, links assinados de fotos ou endereços reais de clientes.
2. Publique dois ou três imóveis com fotos próprias ou autorizadas na mesma região. A carga inicial não inclui fotos. Varie preços, área e comodidades para dar sentido à comparação.
3. Registre a busca e a comparação antes de aprovar uma proposta. Deixe ao menos uma proposta pendente e aprove outra com início hoje para mostrar uma residência ativa e uma carteira com ocupação.
4. Use a mesma largura de janela e zoom no desktop, de preferência 1920 × 1080. Capture a área da página sem abas, modo de inspeção, indicadores de desenvolvimento ou barras do sistema. Preserve os créditos dos mapas.
5. Exporte em WebP com texto legível. Se usar PNG, atualize a extensão no link. Confira o resultado em tela pequena antes de publicar.

## Seleção de imagens

| Arquivo | O que mostrar | Prioridade |
|---|---|---|
| `landing.webp` | A página inicial com a busca em destaque, para a capa | Essencial |
| `search.webp` | Mapa com marcadores e imóveis com fotos na mesma região | Essencial |
| `search-filters.webp` | Filtros avançados com critérios preenchidos | Complementar |
| `property-details.webp` | Galeria, aluguel, características e ação de candidatura | Essencial |
| `authentication.webp` | Cadastro com escolha de perfil e campos sem dados pessoais | Complementar |
| `favorites.webp` | Pelo menos dois imóveis salvos | Essencial |
| `property-comparison.webp` | Imóveis lado a lado, com diferenças de preço e custos | Essencial |
| `expenses.webp` | Renda e despesas fictícias, com o resultado do cálculo | Essencial |
| `tenant-applications.webp` | Propostas em estados diferentes no painel do inquilino | Essencial |
| `residences.webp` | Residência com contrato ativo e histórico | Essencial |
| `reviews.webp` | Avaliação de um imóvel com nota e comentário | Complementar |
| `alerts.webp` | Critérios de busca e frequência do alerta | Essencial |
| `manager-properties.webp` | Carteira do gestor com fotos e imóveis disponíveis | Essencial |
| `create-property.webp` | Informações básicas e valores por prazo no formulário | Essencial |
| `property-photos.webp` | Prévia das fotos antes de criar o anúncio | Complementar |
| `manager-applications.webp` | Propostas recebidas, dados dos candidatos e ações do gestor | Essencial |
| `approval.webp` | Confirmação do início e duração do contrato | Complementar |
| `portfolio.webp` | Ocupação e receita depois de aprovar uma proposta | Essencial |
| `listing-health.webp` | Pontuação, recomendações e referência de preço | Essencial |
| `notifications.webp` | Sino aberto com uma decisão ou queda de preço | Complementar |
| `settings.webp` | Perfil fictício sem informações de uma conta real | Complementar |
| `email-alert.webp` | Corpo do alerta com imóveis e imagens no Mailpit | Essencial |
| `email-report.webp` | Resumo diário com vários imóveis em uma mensagem | Essencial |
| `mobile.webp` | Busca ou detalhes na largura de um celular | Complementar |

## Publicação

Use a capa logo após a apresentação. Nas demais seções, escolha uma imagem principal e agrupe as complementares em blocos expansíveis. Use caminhos relativos à raiz do repositório, com a mesma capitalização dos arquivos. Exemplo para colar no README após adicionar as imagens correspondentes:

```markdown
![Mapa de Pasadena com imóveis disponíveis e preços mensais](docs/screenshots/search.webp)

<details>
<summary>Ver a comparação e o orçamento mensal</summary>

![Comparação de dois imóveis favoritos](docs/screenshots/property-comparison.webp)

![Estimativa do custo mensal da moradia](docs/screenshots/expenses.webp)

</details>
```

Revise o resultado no GitHub em desktop e celular. Evite incluir telas vazias ou repetir a mesma imagem em várias seções.
