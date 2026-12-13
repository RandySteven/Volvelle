CREATE TABLE IF NOT EXISTS player (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL,
    position_name TEXT,
    x_coordinate FLOAT,
    y_coordinate FLOAT
);

CREATE TABLE IF NOT EXISTS enemies (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL,
    hp INT DEFAULT 0
);

CREATE TABLE IF NOT EXISTS allies (

);

CREATE TABLE IF NOT EXISTS items (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL,
    category TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS item_sell_prices (
    id INTEGER PRIMARY KEY,
    town_id INTEGER NOT NULL,
    item_id INTEGER NOT NULL
);