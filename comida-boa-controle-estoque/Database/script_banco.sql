CREATE TABLE IF NOT EXISTS usuarios (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nome TEXT NOT NULL,
    login TEXT NOT NULL UNIQUE,
    senha TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS categorias (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nome TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS produtos (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nome TEXT NOT NULL,
    categoria_id INTEGER NOT NULL,
    unidade TEXT NOT NULL,
    quantidade_atual REAL NOT NULL DEFAULT 0,
    estoque_minimo REAL NOT NULL DEFAULT 0,
    quantidade_critica REAL NOT NULL DEFAULT 0,
    preco_medio REAL NOT NULL DEFAULT 0,
    ativo INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (categoria_id) REFERENCES categorias(id)
);

CREATE TABLE IF NOT EXISTS movimentacoes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    produto_id INTEGER NOT NULL,
    tipo TEXT NOT NULL CHECK (tipo IN ('Entrada','Saída')),
    quantidade REAL NOT NULL,
    preco_unitario REAL,
    data_movimentacao TEXT NOT NULL,
    observacao TEXT,
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

INSERT OR IGNORE INTO usuarios (id, nome, login, senha) VALUES (1, 'Administrador', 'admin', '123');
INSERT OR IGNORE INTO categorias (id, nome) VALUES
(1, 'Hortifruti'),
(2, 'Carnes'),
(3, 'Laticínios'),
(4, 'Mercearia'),
(5, 'Bebidas');

INSERT OR IGNORE INTO produtos (id, nome, categoria_id, unidade, quantidade_atual, estoque_minimo, quantidade_critica, preco_medio) VALUES
(1, 'Arroz', 4, 'kg', 8, 15, 5, 7.50),
(2, 'Tomate', 1, 'kg', 3, 10, 4, 8.00),
(3, 'Queijo Mussarela', 3, 'kg', 2, 8, 3, 28.00),
(4, 'Carne Bovina', 2, 'kg', 12, 20, 8, 39.90),
(5, 'Refrigerante', 5, 'un', 18, 30, 10, 5.50);

-- Observação: a tela Lista de Compras funciona como checklist e registra entradas com quantidade e preço unitário.
-- A tela Saída de Ingredientes registra somente baixas/saídas do estoque.
