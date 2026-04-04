CREATE DATABASE investtrack;
USE investtrack;

CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE assets (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ticker VARCHAR(20) NOT NULL UNIQUE,
    name VARCHAR(150) NOT NULL,
    current_price DECIMAL(15,2) NOT NULL,
    pl DECIMAL(10,2) NULL,
    dy DECIMAL(10,2) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE portfolio_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    asset_id INT NOT NULL,
    quantity DECIMAL(15,4) NOT NULL,
    average_price DECIMAL(15,2) NOT NULL,
    invested_amount DECIMAL(15,2) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_portfolio_user FOREIGN KEY (user_id) REFERENCES users(id),
    CONSTRAINT fk_portfolio_asset FOREIGN KEY (asset_id) REFERENCES assets(id)
);

CREATE TABLE operations (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    asset_id INT NOT NULL,
    operation_type ENUM('BUY', 'SELL') NOT NULL,
    quantity DECIMAL(15,4) NOT NULL,
    unit_price DECIMAL(15,2) NOT NULL,
    total_amount DECIMAL(15,2) NOT NULL,
    operation_date DATETIME NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_operation_user FOREIGN KEY (user_id) REFERENCES users(id),
    CONSTRAINT fk_operation_asset FOREIGN KEY (asset_id) REFERENCES assets(id)
);

INSERT INTO assets (ticker, name, current_price, pl, dy, created_at, updated_at)
VALUES
('BBAS3', 'Banco do Brasil', 52.30, 5.20, 9.50, NOW(), NOW()),
('PETR4', 'Petrobras PN', 36.80, 4.80, 12.00, NOW(), NOW()),
('VALE3', 'Vale ON', 68.40, 6.10, 8.20, NOW(), NOW()),
('ITUB4', 'Itaú Unibanco PN', 31.75, 8.50, 6.10, NOW(), NOW()),
('ABEV3', 'Ambev ON', 13.20, 14.30, 4.50, NOW(), NOW()),
('MGLU3', 'Magazine Luiza ON', 2.85, NULL, 0.00, NOW(), NOW()),
('WEGE3', 'WEG ON', 38.90, 28.00, 1.20, NOW(), NOW()),
('BPAC11', 'BTG Pactual Units', 33.60, 10.20, 5.80, NOW(), NOW());
