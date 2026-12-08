CREATE DATABASE IF NOT EXISTS monipet_db;

USE monipet_db;

CREATE TABLE IF NOT EXISTS houses (

    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    address VARCHAR(100) NULL
    
);

CREATE TABLE IF NOT EXISTS users (

    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL
);

CREATE TABLE IF NOT EXISTS user_houses (

    user_id INT,
    house_id INT,
    PRIMARY KEY (user_id, house_id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (house_id) REFERENCES houses(id)

);

CREATE TABLE IF NOT EXISTS pets (

    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    species VARCHAR(50) NOT NULL,
    race VARCHAR(50) NULL,
    house_id INT,
    state TINYINT NOT NULL DEFAULT 0,
    FOREIGN KEY (house_id) REFERENCES houses(id)

);

CREATE TABLE IF NOT EXISTS tasks (

    id INT AUTO_INCREMENT PRIMARY KEY,
    horary TIME NOT NULL,
    activity tinyint NOT NULL,
    pet_id INT,
    FOREIGN KEY (pet_id) REFERENCES pets(id)
    
);

CREATE TABLE IF NOT EXISTS completedTasks (

    id INT AUTO_INCREMENT PRIMARY KEY,
    task_id INT,
    completed_at DATETIME NOT NULL,
    FOREIGN KEY (task_id) REFERENCES tasks(id)
    
);