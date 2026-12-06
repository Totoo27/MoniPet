CREATE DATABASE IF NOT EXISTS monipet_db;

USE monipet_db;

CREATE TABLE IF NOT EXISTS pets (

    id INT PRIMARY KEY,
    alias VARCHAR(30) NOT NULL,


);

CREATE TABLE IF NOT EXISTS schedules (

    horary 
    typeOf ENUM("" , "") NOT NULL; 

);