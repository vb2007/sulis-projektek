CREATE VIEW `jelentkezesek` AS
SELECT
    `idopontok`.`paciens`,
    `idopontok`.`idopont`,
    `orvosok`.`nev` AS `orvos_neve`,
    `orvosok`.`szakterulet`
FROM `idopontok`
    INNER JOIN `orvosok`
        ON `idopontok`.`orvos_id` = `orvosok`.`id`;