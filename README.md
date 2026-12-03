# Sistema Gerenciador de Papelaria
Aplicação desktop desenvolvida em **C# Windows Forms (.NET)** integrada com banco de dados relacional **MySQL** para o gerenciamento completo das operações de uma papelaria.

## Objetivo do Sistema
Automatizar e centralizar o controle de estoque, cadastro de clientes, fornecedores, categorias, produtos, usuários e registro de vendas com baixa automática de mercadorias e emissão de relatórios.

## Tecnologias Utilizadas
* **Linguagem:** C# (.NET Windows Forms)
* **Banco de Dados:** MySQL (`MySql.Data`)
* **Arquitetura:** Camadas (`Connection`, `Model`, `DAO`, `Forms`) com Programação Orientada a Objetos (POO)
* **Controle de Versão:** Git e GitHub

## Nome
* [Maisa Socorro Dos Santos RA: 924202446]


## Modelo do Banco de Dados
O banco de dados `papelaria_db` possui 14 tabelas normalizadas e 4 relacionamentos muitos-para-muitos (`ItensVenda`, `FornecedorProduto`, `PromocaoProduto` e `ItensPedidoCompra`).
* A documentação completa (MER e Modelo Físico) encontra-se em `docs/Modelagem.pdf`.

## Passo a Passo para Criação do Banco de Dados
1. Abra o **MySQL Workbench** e conecte-se ao servidor local.
2. Abra o arquivo `database/script_papelaria.sql`.
3. Execute o script completo (`Ctrl + Shift + Enter`) para criar o schema `papelaria_db`, as tabelas e inserir a massa de dados de demonstração.

## Passo a Passo para Instalação e Execução
1. Clone este repositório:
   ```bash
   git clone [https://github.com/SEU-USUARIO/SistemaPapelaria.git](https://github.com/SEU-USUARIO/SistemaPapelaria.git)