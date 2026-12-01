CREATE TABLE `idopontok` (
    `id` INT AUTO_INCREMENT,
    `orvos_id` INT,
    `paciens` VARCHAR(50),
    `idopont` DATETIME,
    PRIMARY KEY (`id`),
    FOREIGN KEY (`orvos_id`) REFERENCES orvosok(`id`)
);