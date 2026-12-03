DROP DATABASE IF EXISTS papelaria_db;
CREATE DATABASE papelaria_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE papelaria_db;

-- Tabela de Usuários (Login e Permissões)
CREATE TABLE Usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    login VARCHAR(50) NOT NULL UNIQUE,
    senha VARCHAR(255) NOT NULL,
    perfil ENUM('Administrador', 'Vendedor', 'Estoquista') NOT NULL DEFAULT 'Vendedor',
    ativo BOOLEAN NOT NULL DEFAULT TRUE
);

-- Tabela de Clientes
CREATE TABLE Clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    telefone VARCHAR(20),
    email VARCHAR(100),
    endereco VARCHAR(200),
    data_cadastro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabela de Categorias
CREATE TABLE Categorias (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(80) NOT NULL UNIQUE,
    descricao VARCHAR(255)
);

-- Tabela de Fornecedores
CREATE TABLE Fornecedores (
    id_fornecedor INT AUTO_INCREMENT PRIMARY KEY,
    razao_social VARCHAR(120) NOT NULL,
    cnpj VARCHAR(18) NOT NULL UNIQUE,
    telefone VARCHAR(20),
    email VARCHAR(100),
    cidade VARCHAR(80)
);

-- Tabela de Produtos
CREATE TABLE Produtos (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(120) NOT NULL,
    codigo_barras VARCHAR(50) UNIQUE,
    preco_custo DECIMAL(10, 2) NOT NULL CHECK (preco_custo >= 0),
    preco_venda DECIMAL(10, 2) NOT NULL CHECK (preco_venda >= 0),
    id_categoria INT NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_produto_categoria FOREIGN KEY (id_categoria) REFERENCES Categorias(id_categoria)
);

-- Tabela de Estoque (1:1 com Produtos + Histórico de Movimentação)
CREATE TABLE Estoque (
    id_estoque INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL UNIQUE,
    quantidade_atual INT NOT NULL DEFAULT 0 CHECK (quantidade_atual >= 0),
    estoque_minimo INT NOT NULL DEFAULT 5 CHECK (estoque_minimo >= 0),
    ultima_atualizacao DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_estoque_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto) ON DELETE CASCADE
);

-- Tabela de Movimentações de Estoque (Entrada e Saída manual/venda)
CREATE TABLE MovimentacoesEstoque (
    id_movimentacao INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL,
    id_usuario INT NOT NULL,
    tipo ENUM('ENTRADA', 'SAIDA') NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    motivo VARCHAR(150) NOT NULL,
    data_movimentacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_mov_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto),
    CONSTRAINT fk_mov_usuario FOREIGN KEY (id_usuario) REFERENCES Usuarios(id_usuario)
);

-- Tabela de Vendas
CREATE TABLE Vendas (
    id_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT NULL, -- Permite venda balcão sem cliente identificado
    id_usuario INT NOT NULL,
    data_venda DATETIME DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    forma_pagamento ENUM('Dinheiro', 'Cartão de Crédito', 'Cartão de Débito', 'PIX') NOT NULL,
    CONSTRAINT fk_venda_cliente FOREIGN KEY (id_cliente) REFERENCES Clientes(id_cliente),
    CONSTRAINT fk_venda_usuario FOREIGN KEY (id_usuario) REFERENCES Usuarios(id_usuario)
);

-- Tabela Associativa N:N (1º N:N): ItensVenda (Venda <-> Produto)
CREATE TABLE ItensVenda (
    id_item_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_venda INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    preco_unitario DECIMAL(10, 2) NOT NULL,
    subtotal DECIMAL(10, 2) NOT NULL,
    CONSTRAINT fk_iv_venda FOREIGN KEY (id_venda) REFERENCES Vendas(id_venda) ON DELETE CASCADE,
    CONSTRAINT fk_iv_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto)
);

-- Tabela Associativa N:N (2º N:N): FornecedorProduto (Fornecedor <-> Produto)
CREATE TABLE FornecedorProduto (
    id_fornecedor INT NOT NULL,
    id_produto INT NOT NULL,
    preco_fornecimento DECIMAL(10, 2) NOT NULL,
    prazo_entrega_dias INT DEFAULT 5,
    PRIMARY KEY (id_fornecedor, id_produto),
    CONSTRAINT fk_fp_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES Fornecedores(id_fornecedor) ON DELETE CASCADE,
    CONSTRAINT fk_fp_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto) ON DELETE CASCADE
);

-- Tabela de Promoções
CREATE TABLE Promocoes (
    id_promocao INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    desconto_percentual DECIMAL(5, 2) NOT NULL CHECK (desconto_percentual > 0 AND desconto_percentual <= 100),
    data_inicio DATE NOT NULL,
    data_fim DATE NOT NULL,
    ativa BOOLEAN NOT NULL DEFAULT TRUE
);

-- Tabela Associativa N:N (3º N:N): PromocaoProduto (Promoção <-> Produto)
CREATE TABLE PromocaoProduto (
    id_promocao INT NOT NULL,
    id_produto INT NOT NULL,
    PRIMARY KEY (id_promocao, id_produto),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (id_promocao) REFERENCES Promocoes(id_promocao) ON DELETE CASCADE,
    CONSTRAINT fk_pp_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto) ON DELETE CASCADE
);

-- Tabela de Pedidos de Compra
CREATE TABLE PedidosCompra (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_fornecedor INT NOT NULL,
    id_usuario INT NOT NULL,
    data_pedido DATETIME DEFAULT CURRENT_TIMESTAMP,
    status ENUM('Pendente', 'Recebido', 'Cancelado') NOT NULL DEFAULT 'Pendente',
    valor_total DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    CONSTRAINT fk_pc_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES Fornecedores(id_fornecedor),
    CONSTRAINT fk_pc_usuario FOREIGN KEY (id_usuario) REFERENCES Usuarios(id_usuario)
);

-- Tabela Associativa N:N (4º N:N): ItensPedidoCompra (PedidoCompra <-> Produto)
CREATE TABLE ItensPedidoCompra (
    id_item_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    custo_unitario DECIMAL(10, 2) NOT NULL,
    CONSTRAINT fk_ipc_pedido FOREIGN KEY (id_pedido) REFERENCES PedidosCompra(id_pedido) ON DELETE CASCADE,
    CONSTRAINT fk_ipc_produto FOREIGN KEY (id_produto) REFERENCES Produtos(id_produto)
);

-- ==========================================================
-- DADOS PARA TESTE
-- ==========================================================

INSERT INTO Usuarios (nome, login, senha, perfil) VALUES
('Administrador Geral', 'admin', '1234', 'Administrador'),
('Mariana Silva', 'mariana', '1234', 'Vendedor'),
('Carlos Oliveira', 'carlos', '1234', 'Estoquista');

INSERT INTO Categorias (nome, descricao) VALUES
('Material Escolar', 'Cadernos, lápis, borrachas, mochilas e estojos'),
('Escritório', 'Pastas, grampeadores, papéis A4 e organizadores'),
('Informática', 'Cartuchos, toners, mouses, teclados e cabos'),
('Livros e Literatura', 'Livros didáticos, paradidáticos e literatura geral');

INSERT INTO Fornecedores (razao_social, cnpj, telefone, email, cidade) VALUES
('Distribuidora Papel & Cia Ltda', '12.345.678/0001-90', '(11) 3333-4444', 'contato@papelecia.com.br', 'São Paulo'),
('Suprimentos Tech Brasil S/A', '98.765.432/0001-10', '(11) 4002-8922', 'vendas@techbrasil.com.br', 'Barueri'),
('Editora Horizonte Livros', '45.678.912/0001-55', '(11) 3222-1100', 'comercial@editorahorizonte.com.br', 'São Paulo');

INSERT INTO Clientes (nome, cpf, telefone, email, endereco) VALUES
('Ana Beatriz Souza', '111.222.333-44', '(11) 98888-1111', 'ana.souza@email.com', 'Rua das Flores, 120 - SP'),
('Bruno Henrique Costa', '222.333.444-55', '(11) 97777-2222', 'bruno.costa@email.com', 'Av. Paulista, 1500 - SP'),
('Camila Ferreira Lima', '333.444.555-66', '(11) 96666-3333', 'camila.lima@email.com', 'Rua Augusta, 450 - SP'),
('Diego Martins Santos', '444.555.666-77', '(11) 95555-4444', 'diego.santos@email.com', 'Rua Vergueiro, 890 - SP');

INSERT INTO Produtos (nome, codigo_barras, preco_custo, preco_venda, id_categoria) VALUES
('Caderno Universitário 10 Matérias', '7891000100011', 12.50, 24.90, 1),
('Caneta Esferográfica Azul (Caixa c/ 50)', '7891000100028', 18.00, 35.00, 1),
('Resma Papel Sulfite A4 500 Folhas', '7891000200018', 19.50, 32.90, 2),
('Grampeador Metálico Grande', '7891000200025', 15.00, 29.90, 2),
('Cartucho de Tinta Preto Original', '7891000300015', 45.00, 79.90, 3),
('Mouse Óptico USB com Fio', '7891000300022', 14.00, 28.00, 3),
('Livro: Engenharia de Software Moderna', '9788500000010', 55.00, 89.90, 4);

-- Dados para estoque
INSERT INTO Estoque (id_produto, quantidade_atual, estoque_minimo) VALUES
(1, 45, 10),
(2, 30, 8),
(3, 60, 15),
(4, 3, 5),  -- ESTOQUE BAIXO
(5, 2, 6),  -- ESTOQUE BAIXO
(6, 20, 5),
(7, 12, 4);

-- Relacionamento N:N Fornecedor <-> Produto
INSERT INTO FornecedorProduto (id_fornecedor, id_produto, preco_fornecimento, prazo_entrega_dias) VALUES
(1, 1, 12.50, 3),
(1, 2, 18.00, 3),
(1, 3, 19.50, 2),
(1, 4, 15.00, 4),
(2, 5, 45.00, 5),
(2, 6, 14.00, 2),
(3, 7, 55.00, 7);

-- Promoções e Relacionamento N:N Promoção <-> Produto
INSERT INTO Promocoes (nome, desconto_percentual, data_inicio, data_fim, ativa) VALUES
('Volta às Aulas 2026', 15.00, '2026-11-01', '2026-12-31', TRUE),
('Semana Tech Escritório', 10.00, '2026-12-01', '2026-12-15', TRUE);

INSERT INTO PromocaoProduto (id_promocao, id_produto) VALUES
(1, 1),
(1, 2),
(2, 5),
(2, 6);

-- Venda de para o Histórico/Relatório já vir populado
INSERT INTO Vendas (id_cliente, id_usuario, valor_total, forma_pagamento) VALUES
(1, 2, 82.70, 'PIX');

INSERT INTO ItensVenda (id_venda, id_produto, quantidade, preco_unitario, subtotal) VALUES
(1, 1, 2, 24.90, 49.80),
(1, 3, 1, 32.90, 32.90);

INSERT INTO MovimentacoesEstoque (id_produto, id_usuario, tipo, quantidade, motivo) VALUES
(1, 2, 'SAIDA', 2, 'Venda #1'),
(3, 2, 'SAIDA', 1, 'Venda #1');

-- Pedido de Compra 
INSERT INTO PedidosCompra (id_fornecedor, id_usuario, status, valor_total) VALUES
(2, 3, 'Pendente', 450.00);

INSERT INTO ItensPedidoCompra (id_pedido, id_produto, quantidade, custo_unitario) VALUES
(1, 5, 10, 45.00);